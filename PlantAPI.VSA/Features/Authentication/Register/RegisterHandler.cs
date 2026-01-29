using System.Security.Authentication;
using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Auth;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Enums;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Authentication.Register;

public class RegisterHandler
{
    private readonly PasswordHasher _passwordHasher;
    private readonly PlantsDbContext _context;

    public RegisterHandler(PasswordHasher passwordHasher, PlantsDbContext context)
    {
        _passwordHasher = passwordHasher;
        _context = context;
    }

    public async Task<RegisterResponse> HandleAsync(RegisterRequest registerRequest)
    {
        var existingUser = await _context.Users
            .Where(u => u.Username == registerRequest.Username || u.Email == registerRequest.Email)
            .FirstOrDefaultAsync();

        if (existingUser is not null)
        {
            if (existingUser.Username == registerRequest.Username)
                throw new DuplicateValueException("Username is Already Taken");
        
            if (existingUser.Email == registerRequest.Email)
                throw new DuplicateValueException("Email is Already Taken");    
        }
        
        if (registerRequest.Password != registerRequest.ConfirmPassword)
            throw new InvalidCredentialsException("Password and Confirm Password do not match");

        var user = new Shared.Entities.User()
        {
            Username = registerRequest.Username,
            Email = registerRequest.Email,
            PasswordHash = _passwordHasher.HashPassword(registerRequest.Password),
            Role = UserRole.User,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var createdUser = await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return MapToRegisterResponse(createdUser.Entity);
    }

    private RegisterResponse MapToRegisterResponse(Shared.Entities.User user)
    {
        return new RegisterResponse()
        {
            Id = user.Id,
            UserName = user.Username,
            Email = user.Email,
            Role = user.Role,
        };
    }
}