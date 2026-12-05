using System.Text.Json.Serialization;
using SchoolAccount.Collect.Api.Extensions;
using SchoolAccount.Collect.Api.Infrastructure;

namespace SchoolAccount.Collect.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IWebHostEnvironment env,
        IConfiguration configuration
    )
    {
        services.AddConfiguredOpenTelemetry(configuration, env);
        services.AddConfiguredOpenApi();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddValidation();
        ReturnEnumsAsString(services);
        return services;
    }

    private static void ReturnEnumsAsString(IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter())
        );
    }
}
