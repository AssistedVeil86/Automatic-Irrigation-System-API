using System.Security.Claims;
using PlantAPI.VSA.Features.Plant.Create;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Plant.Update;

public static class UpdatePlantEndpoint
{
    public static RouteGroupBuilder MapUpdatePlantEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPut("{plantId:int}", async (PlantRequest request, UpdatePlantHandler handler, int plantId, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(request, plantId, userId);
            return Results.Ok(result);
        })
            .WithName("UpdatePlant")
            .Produces<PlantResponse>()
            .WithRequestValidation<PlantRequest>();
        
        return groupBuilder;
    }
}