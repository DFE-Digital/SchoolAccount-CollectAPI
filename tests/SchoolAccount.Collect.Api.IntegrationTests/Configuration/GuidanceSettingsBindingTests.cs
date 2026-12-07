using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class GuidanceSettingsBindingTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Guidance_base_url_binds_from_configuration()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Guidance:BaseUrl"] = "https://example.test/guidance/",
                        }
                    )
            )
        );

        // Act
        GuidanceSettings settings = configuredFactory
            .Services.GetRequiredService<IOptions<GuidanceSettings>>()
            .Value;

        // Assert
        settings.BaseUrl.ShouldBe("https://example.test/guidance/");
    }
}
