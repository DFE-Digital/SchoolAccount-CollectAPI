using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Infrastructure.Actions.GetAction;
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
        services.AddScoped<CollectionDatesReader>();
        services.AddScoped<StubCollectionDatesReader>();
        services.AddScoped<ICollectionDatesReader>(ResolveCollectionDatesReader);

        return services;
    }

    private static ICollectionDatesReader ResolveCollectionDatesReader(
        IServiceProvider serviceProvider
    )
    {
        bool useStub = serviceProvider
            .GetRequiredService<IOptionsSnapshot<CollectionDatesSettings>>()
            .Value.UseStub;

        if (useStub)
        {
            return serviceProvider.GetRequiredService<StubCollectionDatesReader>();
        }

        return serviceProvider.GetRequiredService<CollectionDatesReader>();
    }
}
