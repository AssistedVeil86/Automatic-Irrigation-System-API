namespace PlantAPI.VSA.Features.Authentication.Register;

public sealed record RegisterRequest
{
    public string Username  { get; init; } = String.Empty;
    public string Password { get; init; } = String.Empty;
    public string ConfirmPassword { get; init; } = String.Empty;
    public string Email { get; init; } = String.Empty;
}