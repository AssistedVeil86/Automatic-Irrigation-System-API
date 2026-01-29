using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Plant.GetById;

public static class GetPlantByIdEndpoint
{
    public static RouteGroupBuilder MapGetPlantByIdEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("{plantId:int}", async (GetPlantByIdHandler handler, int plantId, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(plantId, userId);
            return Results.Ok(result);
        })
            .WithName("GetPlantById")
            .Produces<PlantResponse>();
        
        return groupBuilder;
    }
}