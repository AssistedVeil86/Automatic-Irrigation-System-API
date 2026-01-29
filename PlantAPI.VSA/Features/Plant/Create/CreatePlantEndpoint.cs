using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Plant.Create;

public static class CreatePlantEndpoint
{
    public static RouteGroupBuilder MapCreatePlantEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("/", async (PlantRequest request, CreatePlantHandler handler, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(request, userId);
            return Results.Created(nameof(MapCreatePlantEndpoint), result);
        })
            .WithName("CreatePlant")
            .Produces<PlantResponse>(StatusCodes.Status201Created)
            .WithRequestValidation<PlantRequest>();
        
        return groupBuilder;
    }
}