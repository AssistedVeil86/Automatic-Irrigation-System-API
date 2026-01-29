using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Lectures.GetPaginated;

public class GetPaginatedHandler
{
    private readonly PlantsDbContext _context;

    public GetPaginatedHandler(PlantsDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
    }

    public async Task<PaginatedResponse> HandleAsync(int plantId, int userId, int page, int pageSize)
    {
        if (plantId <= 0)
            throw new InvalidEntityIdException("Plant Id must greater than 0");
        
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new CustomNotFoundException("User was not found");
        
        var plantExists = await _context.Plants.AnyAsync(p => p.Id == plantId && p.UserId == userId);
        if (!plantExists)
            throw new CustomForbiddenAccess("You don't have access to that Plant");

        var lectures = await _context.Lectures.AsNoTracking()
            .Where(l => l.PlantId == plantId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new LectureResponse()
            {
                Moisture = l.Moisture,
                Temperature = l.Temperature,
                WateredCount = l.WateredCount,
                WateredDate = l.WateredDate,
                PlantId = l.PlantId
            }).ToListAsync();
        
        var lecturesCount = lectures.Count();

        return MapToPaginatedDto(lectures, lecturesCount);
    }
    
    private PaginatedResponse MapToPaginatedDto(List<LectureResponse> lectures, int lectureCount)
    {
        return new PaginatedResponse()
        {
            Lectures = lectures,
            LecturesCount = lectureCount
        };
    }
}