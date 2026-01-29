using PlantAPI.VSA.Shared.Enums;

namespace PlantAPI.VSA.Features.Authentication.Register;

public sealed record RegisterResponse
{
    public int Id { get; init; }
    public string UserName { get; init; } = String.Empty;
    public string Email { get; init; } = String.Empty;
    public UserRole Role { get; init; }
}