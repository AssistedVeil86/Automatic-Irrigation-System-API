using System.Security.Claims;
using PlantAPI.VSA.Infrastructure.Extensions;

namespace PlantAPI.VSA.Features.Authentication.Logout;

public static class LogoutEndpoint
{
    public static RouteGroupBuilder MapLogoutEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("logout", async (LogoutHandler handler, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            
            var result = await handler.HandleAsync(userId);
            return Results.Ok(result);
        })
            .Produces(StatusCodes.Status200OK);
        
        
        return groupBuilder;
    }
}