using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class ActionsSettingsStartupTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Startup_fails_when_an_action_has_no_id()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?> { ["Actions:Definitions:0:Id"] = "" }
                    )
            )
        );

        // Act & Assert
        OptionsValidationException exception = Should.Throw<OptionsValidationException>(() =>
            configuredFactory.CreateClient()
        );
        exception.Message.ShouldContain("Id");
    }
}
