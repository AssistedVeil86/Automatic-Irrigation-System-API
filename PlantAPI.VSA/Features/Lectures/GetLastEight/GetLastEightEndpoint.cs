using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Lectures.GetLastEight;

public static class GetLastEightEndpoint
{
    public static RouteGroupBuilder MapGetLastEightEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/lastEight/{plantId:int}", async (GetLastEightHandler handler, int plantId, ClaimsPrincipal user) =>
        {   
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(plantId, userId);
            return Results.Ok(result);
        })
            .WithName("GetLastEightLectures")
            .Produces<List<LectureResponse>>(StatusCodes.Status200OK);
        
        return groupBuilder;
    }
}