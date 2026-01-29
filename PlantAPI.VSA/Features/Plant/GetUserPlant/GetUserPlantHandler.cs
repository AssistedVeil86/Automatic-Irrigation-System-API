using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Plant.GetUserPlant;

public class GetUserPlantHandler
{
    private readonly PlantsDbContext _context;

    public GetUserPlantHandler(PlantsDbContext context)
    {
        _context = context;
    }

    public async Task<PlantResponse> HandleAsync(int userId)
    {
        var plant = await _context.Plants
            .SingleOrDefaultAsync(p => p.UserId == userId);

        if (plant is null)
            throw new CustomNotFoundException("You haven't created a Plant");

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