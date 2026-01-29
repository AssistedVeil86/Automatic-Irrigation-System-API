using Microsoft.AspNetCore.Mvc;

namespace PlantAPI.VSA.Shared.Exceptions;

public class CustomForbiddenAccess : CustomBaseException
{
    public CustomForbiddenAccess(string message) : base(message)
    {
    }

    public override int StatusCode { get; } = StatusCodes.Status403Forbidden;
    
    public override ProblemDetails GetProblemDetails()
    {
        return new ProblemDetails
        {
            Title = "Resource Access Not Allowed",
            Detail = $"{GetType().Name}: {Message}",
            Status = StatusCode,
        };
    }
}