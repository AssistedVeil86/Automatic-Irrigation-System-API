namespace PlantAPI.VSA.Shared.DTOs;

public sealed record TokenResponse
{
    public string AccessToken { get; init; } = String.Empty;
    public string RefreshToken { get; init; } = String.Empty;
    public DateTime AccessTokenExpiryTime { get; init; }
    public DateTime RefreshTokenExpiryTime { get; init; } 
}