using Microsoft.AspNetCore.Mvc;

namespace PlantAPI.VSA.Shared.Exceptions;

public class InvalidEntityIdException : CustomBaseException
{
    public InvalidEntityIdException(string message) : base(message)
    {
    }

    public override int StatusCode { get; } = StatusCodes.Status400BadRequest;
    
    public override ProblemDetails GetProblemDetails()
    {
        return new ProblemDetails()
        {
            Title = "Invalid Entity Id",
            Detail = $"{GetType().Name}: {Message}",
            Status = StatusCode,
        };
    }
}