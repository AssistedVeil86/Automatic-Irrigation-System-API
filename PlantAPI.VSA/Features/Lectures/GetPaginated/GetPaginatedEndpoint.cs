using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;

namespace PlantAPI.VSA.Features.Lectures.GetPaginated;

public static class GetPaginatedEndpoint
{
    public static RouteGroupBuilder MapGetPaginatedEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("{plantId:Int}", async (GetPaginatedHandler handler, int plantId, ClaimsPrincipal user, int page = 1, int pageSize = 24) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(plantId, userId, page, pageSize);
            return Results.Ok(result);
        })
            .WithName("GetPaginatedLectures")
            .Produces<PaginatedResponse>();
        
        return groupBuilder;
    }
}