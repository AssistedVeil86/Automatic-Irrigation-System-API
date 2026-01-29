using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Plant.Update;

public class UpdatePlantHandler
{
    private readonly PlantsDbContext _context;

    public UpdatePlantHandler(PlantsDbContext context)
    {
        _context = context;
    }

    public async Task<PlantResponse> HandleAsync(PlantRequest request, int plantId, int userId)
    {
        if (plantId <= 0)
            throw new InvalidEntityIdException("Plant Id must greater than 0");
        
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new CustomNotFoundException("User was not found");
        
        var plant = await _context.Plants.FirstOrDefaultAsync(p => p.Id == plantId && p.UserId == userId);
        
        if (plant is null)
            throw new CustomForbiddenAccess("You don't have access to that Plant");
        
        plant.Name = request.Name;
        plant.Description = request.Description;
        plant.Type = request.Type;
        plant.SunDemand = request.SunDemand;
        plant.IrrigationDemand = request.IrrigationDemand;
        plant.UpdatedAt = DateTime.Now;
        
        await _context.SaveChangesAsync();

        return MapToDto(plant);
    }
    
    private PlantResponse MapToDto(Shared.Entities.Plant plant)
    {
        return new PlantResponse()
        {
            Id = plant.Id,
            Name = plant.Name,
            Description = plant.Description,
            Type = plant.Type,
            SunDemand = plant.SunDemand,
            IrrigationDemand = plant.IrrigationDemand,
            CreatedAt = plant.CreatedAt,
            UpdatedAt = plant.UpdatedAt,
        };
    }
}