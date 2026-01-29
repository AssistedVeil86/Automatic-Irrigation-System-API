using Microsoft.AspNetCore.Mvc;

namespace PlantAPI.VSA.Shared.Exceptions;

public class InvalidAuthException : CustomBaseException
{
    public InvalidAuthException (string message) : base(message)
    {
    }

    public override int StatusCode { get; } = StatusCodes.Status401Unauthorized;

    public override ProblemDetails GetProblemDetails()
    {
        return new ProblemDetails
        {
            Title = "Unauthorized Access",
            Detail = $"{GetType().Name}: {Message}",
            Status = StatusCode,
        };
    }
}