using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Lectures.GetLastEight;

public class GetLastEightHandler
{
    private readonly PlantsDbContext _context;

    public GetLastEightHandler(PlantsDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
    }

    public async Task<List<LectureResponse>> HandleAsync(int plantId, int userId, int count = 8)
    {
        if (plantId <= 0)
            throw new InvalidEntityIdException("Plant Id must greater than 0");
        
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new CustomNotFoundException("User was not found");
        
        var plantExists = await _context.Plants.AnyAsync(p => p.Id == plantId && p.UserId == userId);
        if (!plantExists)
            throw new CustomForbiddenAccess("You don't have access to that Plant");
        
        var today =  DateTime.Today;
        
        var lastEightLectures = await _context.Lectures.AsNoTracking()
            .Where(l => l.PlantId == plantId && l.WateredDate.Date == today)
            .OrderByDescending(l => l.WateredDate)
            .Take(count).Select(l => new LectureResponse()
            {
                Moisture = l.Moisture,
                Temperature = l.Temperature,
                WateredCount = l.WateredCount,
                WateredDate = l.WateredDate,
                PlantId = l.PlantId
            }).ToListAsync();
        
        return lastEightLectures;
    }
}