using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Infrastructure.Actions;
using SchoolAccount.Collect.Infrastructure.Census;

namespace SchoolAccount.Collect.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddServices().AddHealthChecks();

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ICensusReturnStatusReader, CensusReturnStatusReader>();
        services.AddScoped<ActionDatesReader>();
        services.AddScoped<StubActionDatesReader>();
        services.AddScoped(ResolveActionDatesReader);

        return services;
    }

    private static IActionDatesReader ResolveActionDatesReader(IServiceProvider serviceProvider)
    {
        var useDatabase = serviceProvider
            .GetRequiredService<IOptionsSnapshot<CollectionDatesSettings>>()
            .Value.UseDatabase;

        if (useDatabase)
        {
            return serviceProvider.GetRequiredService<ActionDatesReader>();
        }

        return serviceProvider.GetRequiredService<StubActionDatesReader>();
    }
}
