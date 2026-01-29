using Microsoft.AspNetCore.Mvc;

namespace PlantAPI.VSA.Shared.Exceptions;

public class InvalidCredentialsException : CustomBaseException
{
    public InvalidCredentialsException(string message) : base(message)
    {
    }

    public override int StatusCode { get; } = StatusCodes.Status400BadRequest;

    public override ProblemDetails GetProblemDetails()
    {
        return new ProblemDetails()
        {
            Title = "Invalid Credentials",
            Detail = $"{GetType().Name}: {Message}",
            Status = StatusCode,
        };
    }
}