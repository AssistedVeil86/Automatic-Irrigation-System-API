using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Plant.GetUserPlant;

public static class GetUserPlantEndpoint
{
    public static RouteGroupBuilder MapGetUserPlantEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/my-plant", async (GetUserPlantHandler handler, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var result = await handler.HandleAsync(userId);

            return Results.Ok(result);
        })
            .WithName("MyPlant")
            .Produces<PlantResponse>();
        
        return groupBuilder;
    }    
}