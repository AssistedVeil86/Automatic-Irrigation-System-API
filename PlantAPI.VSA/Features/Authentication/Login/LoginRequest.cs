namespace PlantAPI.VSA.Features.Authentication.Login;

public sealed record LoginRequest
{
    public string Email { get; init; } = String.Empty;
    public string Password { get; init; } = String.Empty;
}