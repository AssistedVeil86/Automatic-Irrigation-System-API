using FluentValidation;
using PlantAPI.VSA.Infrastructure.Filters;

namespace PlantAPI.VSA.Infrastructure.Extensions;

public static class ValidationExtensions
{
    public static IServiceCollection RegisterValidators(this IServiceCollection services)
    { 
        services.AddValidatorsFromAssemblyContaining<Program>();
        return services;
    }

    public static RouteHandlerBuilder WithRequestValidation<TRequest>(this RouteHandlerBuilder builder)
    {
        //Encapsulate ValidatorFilter and ValidationProblem400
        return builder.AddEndpointFilter<ValidationFilter<TRequest>>()
            .ProducesValidationProblem();
    }
}