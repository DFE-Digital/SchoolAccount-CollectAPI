using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class CensusSettingsStartupTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Startup_fails_when_the_census_connection_string_is_missing()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?> { ["Census:ConnectionString"] = "" }
                    )
            )
        );

        // Act & Assert
        OptionsValidationException exception = Should.Throw<OptionsValidationException>(() =>
            configuredFactory.CreateClient()
        );
        exception.Message.ShouldContain("ConnectionString");
    }
}
