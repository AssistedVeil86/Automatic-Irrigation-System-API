using PlantAPI.VSA.Infrastructure.Extensions;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Authentication.Login;

public static class LoginEndpoint
{
    public static RouteGroupBuilder MapLoginEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("login", async (LoginRequest loginRequest, LoginHandler handler) =>
        {
            var response = await handler.HandleAsync(loginRequest);
            return Results.Ok(response);
        })
            .WithName("Login")
            .Produces<TokenResponse>()
            .WithRequestValidation<LoginRequest>();
        
        return groupBuilder;
    }
}