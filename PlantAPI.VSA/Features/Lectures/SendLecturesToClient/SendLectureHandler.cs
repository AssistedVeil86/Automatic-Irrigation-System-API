using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Infrastructure.SignalR;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Lectures.SendLecturesToClient;

public class SendLectureHandler
{
    private readonly PlantsDbContext _context;
    private readonly IHubContext<PlantLectureHub> _hubContext;

    public SendLectureHandler(
        PlantsDbContext context, 
        IHubContext<PlantLectureHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<LectureResponse> HandleAsync(LectureRequest request, int plantId, int userId)
    {
        if (plantId <= 0)
            throw new InvalidEntityIdException("Plant Id must greater than 0");
        
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new CustomNotFoundException("User was not found");
        
        var plant = await _context.Plants.FirstOrDefaultAsync(p => p.Id == plantId && p.UserId == userId);

        if (plant is null)
            throw new CustomForbiddenAccess("You don't have access to that Plant");

        var lecture = new Lecture()
        {
            Moisture = request.MoistureValue,
            WateredCount = request.WateredCount,
            Temperature = request.TemperatureValue,
            Plant = plant,
            PlantId = plant.Id,
            WateredDate = DateTime.Now,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        var createdLecture = await _context.Lectures.AddAsync(lecture);
        await _context.SaveChangesAsync();
        
        await _hubContext.Clients.All.SendAsync("ReceiveSensorLecture", 
            createdLecture.Entity.Moisture, createdLecture.Entity.WateredCount, 
            createdLecture.Entity.Temperature, createdLecture.Entity.WateredDate);

        return MapToDto(createdLecture.Entity);
    }

    private LectureResponse MapToDto(Lecture lecture)
    {
        return new LectureResponse()
        {
            Moisture = lecture.Moisture,
            Temperature = lecture.Temperature,
            WateredCount = lecture.WateredCount,
            WateredDate = lecture.WateredDate,
            PlantId = lecture.PlantId
        };
    }
}