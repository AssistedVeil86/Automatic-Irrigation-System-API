using PlantAPI.VSA.Features.Lectures.GetLastEight;
using PlantAPI.VSA.Features.Lectures.GetPaginated;
using PlantAPI.VSA.Features.Lectures.SendLecturesToClient;
using PlantAPI.VSA.Infrastructure.Filters;

namespace PlantAPI.VSA.Features.Lectures;

public static class LectureEndpointsExtensions
{
    public static IServiceCollection RegisterLectureHandlers(this IServiceCollection services)
    {
        services.AddScoped<SendLectureHandler>();
        services.AddScoped<GetLastEightHandler>();
        services.AddScoped<GetPaginatedHandler>();
        
        return services;
    }
    
    public static WebApplication MapLectureEndpoints(this WebApplication app)
    {
        var lectureGroup = app.MapGroup("api/lectures")
            .WithTags("Lectures")
            .AddEndpointFilter<ExceptionFilter>()
            .AddEndpointFilter<LoggingFilter>()
            .RequireAuthorization();

        lectureGroup.MapSendLectureEndpoint();
        lectureGroup.MapGetLastEightEndpoint();
        lectureGroup.MapGetPaginatedEndpoint();

        return app;
    }
}