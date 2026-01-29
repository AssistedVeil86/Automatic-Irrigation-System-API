using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Lectures.SendLecturesToClient;

public static class SendLectureEndpoint
{
    public static RouteGroupBuilder MapSendLectureEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("{plantId:int}", async (LectureRequest request, SendLectureHandler handler, int plantId, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(request, plantId, userId);
            return Results.Ok(result);
        })
            .WithName("SendLecture")
            .Produces<LectureResponse>()
            .WithRequestValidation<LectureRequest>();
        
        return groupBuilder;
    }
}