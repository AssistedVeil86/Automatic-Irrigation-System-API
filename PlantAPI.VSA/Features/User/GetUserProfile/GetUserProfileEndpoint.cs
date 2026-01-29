using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;

namespace PlantAPI.VSA.Features.User.GetUserProfile;

public static class GetUserProfileEndpoint
{
    public static RouteGroupBuilder MapGetUserProfileEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet("/profile", async (GetUserProfileHandler handler, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            var result = await handler.HandleAsync(userId);
            
            return Results.Ok(result);
        });
        
        return groupBuilder;
    }
}