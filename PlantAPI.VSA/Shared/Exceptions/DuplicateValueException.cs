using Microsoft.AspNetCore.Mvc;

namespace PlantAPI.VSA.Shared.Exceptions;

public class DuplicateValueException : CustomBaseException
{
    public DuplicateValueException(string message) : base(message)
    {
    }

    public override int StatusCode { get; } = StatusCodes.Status409Conflict;

    public override ProblemDetails GetProblemDetails()
    {
        return new ProblemDetails()
        {
            Title = "Duplicate Resource",
            Detail = $"{GetType().Name}: {Message}",
            Status = StatusCode,
        };
    }
}