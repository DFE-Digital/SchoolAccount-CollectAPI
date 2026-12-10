using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Infrastructure.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Configuration;

public class CollectionDatesToggleTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("true", typeof(CollectionDatesReader))]
    [InlineData("false", typeof(StubCollectionDatesReader))]
    public void Toggle_selects_the_collection_dates_reader(string useDatabase, Type expectedReader)
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = WithUseDatabase(useDatabase);
        using IServiceScope scope = configuredFactory.Services.CreateScope();

        // Act
        ICollectionDatesReader reader =
            scope.ServiceProvider.GetRequiredService<ICollectionDatesReader>();

        // Assert
        reader.ShouldBeOfType(expectedReader);
    }

    [Fact]
    public void Stub_is_used_when_the_toggle_is_not_configured()
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = WithUseDatabase(null);
        using IServiceScope scope = configuredFactory.Services.CreateScope();

        // Act
        ICollectionDatesReader reader =
            scope.ServiceProvider.GetRequiredService<ICollectionDatesReader>();

        // Assert
        reader.ShouldBeOfType<StubCollectionDatesReader>();
    }

    [Fact]
    public async Task Get_action_returns_the_stubbed_timeline_without_a_database()
    {
        // Arrange
        HttpClient client = WithUseDatabase("false").CreateClient();

        // Act
        HttpResponseMessage response = await client.PostAsync(
            new Uri("/actions/SchoolCensus2026_Autumn", UriKind.Relative),
            content: null,
            TestContext.Current.CancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)
        );
        body.RootElement.GetProperty("timeline").GetArrayLength().ShouldBe(3);
    }

    private WebApplicationFactory<Program> WithUseDatabase(string? useDatabase)
    {
        return factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["CollectionDates:UseDatabase"] = useDatabase,
                        }
                    )
            )
        );
    }
}
