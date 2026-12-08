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
    [InlineData("true", typeof(StubCollectionDatesReader))]
    [InlineData("false", typeof(CollectionDatesReader))]
    public void Toggle_selects_the_collection_dates_reader(string useStub, Type expectedReader)
    {
        // Arrange
        WebApplicationFactory<Program> configuredFactory = WithUseStub(useStub);
        using IServiceScope scope = configuredFactory.Services.CreateScope();

        // Act
        ICollectionDatesReader reader =
            scope.ServiceProvider.GetRequiredService<ICollectionDatesReader>();

        // Assert
        reader.ShouldBeOfType(expectedReader);
    }

    [Fact]
    public async Task Get_action_returns_the_stubbed_timeline_without_a_database()
    {
        // Arrange
        HttpClient client = WithUseStub("true").CreateClient();

        // Act
        HttpResponseMessage response = await client.GetAsync(
            new Uri("/actions/SchoolCensus2026_Autumn", UriKind.Relative),
            TestContext.Current.CancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)
        );
        body.RootElement.GetProperty("timeline").GetArrayLength().ShouldBe(3);
    }

    private WebApplicationFactory<Program> WithUseStub(string useStub)
    {
        return factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration(
                (_, config) =>
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?> { ["CollectionDates:UseStub"] = useStub }
                    )
            )
        );
    }
}
