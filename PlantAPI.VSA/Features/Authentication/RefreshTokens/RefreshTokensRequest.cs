namespace PlantAPI.VSA.Features.Authentication.RefreshTokens;

public sealed record RefreshTokensRequest
{
    public string AccessToken { get; init; } = String.Empty;
    public string RefreshToken { get; init; } = String.Empty;
}
