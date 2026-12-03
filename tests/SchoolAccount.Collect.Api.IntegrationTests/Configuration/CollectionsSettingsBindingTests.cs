using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class CollectionsSettingsBindingTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Collections_are_bound_from_the_collections_section()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Collections:0:Id"] = "test-collection-id",
                            ["Collections:0:DisplayName"] = "Test Collection",
                            ["Collections:0:GuidanceUrl"] = "https://example.test/guidance.json",
                        }
                    )
            )
        );

        // Act
        CollectionsSettings settings = configuredFactory
            .Services.GetRequiredService<IOptions<CollectionsSettings>>()
            .Value;

        // Assert
        settings.Collections.Count.ShouldBe(1);
        Collection collection = settings.Collections[0];
        collection.Id.ShouldBe("test-collection-id");
        collection.DisplayName.ShouldBe("Test Collection");
        collection.GuidanceUrl.ShouldBe("https://example.test/guidance.json");
    }
}
