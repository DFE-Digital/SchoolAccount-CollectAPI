using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class ActionsSettingsBindingTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Actions_are_bound_from_the_actions_section()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Actions:Definitions:0:Id"] = "test-action-id",
                            ["Actions:Definitions:0:DisplayName"] = "Test Action",
                            ["Actions:Definitions:0:GuidanceUrl"] =
                                "https://example.test/guidance.json",
                        }
                    )
            )
        );

        // Act
        ActionsSettings settings = configuredFactory
            .Services.GetRequiredService<IOptions<ActionsSettings>>()
            .Value;

        // Assert
        settings.Definitions.Count.ShouldBe(1);
        ActionDefinition action = settings.Definitions[0];
        action.Id.ShouldBe("test-action-id");
        action.DisplayName.ShouldBe("Test Action");
        action.GuidanceUrl.ShouldBe("https://example.test/guidance.json");
    }
}
