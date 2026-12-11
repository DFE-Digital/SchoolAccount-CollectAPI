using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SchoolAccount.Collect.Api.Endpoints.Shared;
using SchoolAccount.Collect.Api.Endpoints.Status.GetStatuses;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Infrastructure.Actions;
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
        var configuredFactory = WithUseDatabase(useDatabase);
        using var scope = configuredFactory.Services.CreateScope();

        // Act
        var reader = scope.ServiceProvider.GetRequiredService<ICollectionDatesReader>();

        // Assert
        reader.ShouldBeOfType(expectedReader);
    }

    [Fact]
    public void Stub_is_used_when_the_toggle_is_not_configured()
    {
        // Arrange
        var configuredFactory = WithUseDatabase(null);
        using var scope = configuredFactory.Services.CreateScope();

        // Act
        var reader = scope.ServiceProvider.GetRequiredService<ICollectionDatesReader>();

        // Assert
        reader.ShouldBeOfType<StubCollectionDatesReader>();
    }

    [Fact]
    public async Task Get_action_returns_the_stubbed_timeline_without_a_database()
    {
        // Arrange
        var client = WithUseDatabase("false").CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            new Uri("/actions/SchoolCensus2026_Autumn", UriKind.Relative),
            ValidUser(),
            TestContext.Current.CancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)
        );

        var timeline = body.RootElement.GetProperty("timeline");
        timeline.GetArrayLength().ShouldBe(3);
        timeline[0].GetProperty("dateFrom").GetString().ShouldBe("2026-10-01T09:00:00+01:00");
        timeline[1].GetProperty("dateFrom").GetString().ShouldBe("2026-10-28T17:00:00+00:00");
    }

    private static User ValidUser()
    {
        return new User
        {
            Id = "test-user-id",
            Email = "test.user@email.com",
            Organisations =
            [
                new Organisation
                {
                    Id = "test-organisation-id",
                    Name = "test-organisation-name",
                    Category = new Category
                    {
                        Id = "test-category-id",
                        Name = "test-category-name",
                    },
                    Ukprn = "test-ukprn",
                },
            ],
        };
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
