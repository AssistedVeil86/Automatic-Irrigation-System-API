using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Authentication.RefreshTokens;

public static class RefreshTokensEndpoint
{
    public static RouteGroupBuilder MapRefreshTokensEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("RefreshTokens", async (RefreshTokensRequest request, RefreshTokensHandler handler) =>
        {
            var result = await handler.HandleAsync(request);
            return Results.Ok(result);
        })
            .WithName("RefreshTokens")
            .Produces<TokenResponse>();
        
        return groupBuilder;
    }
}