namespace PlantAPI.VSA.Features.Authentication.ResetPassword;

public sealed record ResetPasswordRequest
{
    public string Email { get; init; } = String.Empty;
    public string Password { get; init; } = String.Empty;
    public string ConfirmPassword { get; init; } = String.Empty;
}