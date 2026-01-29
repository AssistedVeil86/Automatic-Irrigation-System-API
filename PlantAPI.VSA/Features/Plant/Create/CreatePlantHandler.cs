using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Plant.Create;

public class CreatePlantHandler
{
    private readonly PlantsDbContext _context;

    public CreatePlantHandler(PlantsDbContext context)
    {
        _context = context;
    }

    public async Task<PlantResponse> HandleAsync(PlantRequest request, int userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user is null)
            throw new CustomNotFoundException($"User was not found");

        var plant = new Shared.Entities.Plant()
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            SunDemand = request.SunDemand,
            IrrigationDemand = request.IrrigationDemand,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            User = user,
            UserId = user.Id
        };

        var createdPlant = await _context.Plants.AddAsync(plant);
        user.Plant = createdPlant.Entity;
        
        await _context.SaveChangesAsync();
        
        return MapToDto(createdPlant.Entity);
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