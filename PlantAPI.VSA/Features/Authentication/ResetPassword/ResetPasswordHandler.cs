using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Auth;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Authentication.ResetPassword;

public class ResetPasswordHandler
{
    private readonly PlantsDbContext _context;
    private readonly PasswordHasher _passwordHasher;

    public ResetPasswordHandler(PlantsDbContext context, PasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> HandleAsync(ResetPasswordRequest resetPasswordRequest)
    {
        if (resetPasswordRequest.Password != resetPasswordRequest.ConfirmPassword)
            throw new InvalidCredentialsException("Passwords do not match.");

        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == resetPasswordRequest.Email);
        
        if (user is null)
            throw new CustomNotFoundException($"User with Email {resetPasswordRequest.Email} not found");
        
        user.PasswordHash = _passwordHasher.HashPassword(resetPasswordRequest.Password);
        user.RefreshToken = String.Empty;
        user.RefreshTokenExpiry = DateTime.MinValue;
        user.UpdatedAt = DateTime.Now;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return true;
    }
}