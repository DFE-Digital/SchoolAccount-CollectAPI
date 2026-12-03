using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Actions.GetAction.Timeline;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Infrastructure.Actions.GetAction.Timeline;
using Shouldly;

namespace SchoolAccount.Collect.Infrastructure.UnitTests.Actions.GetAction.Timeline;

public class CollectionDatesReaderTests
{
    [Fact]
    public async Task GetCollectionDates_returns_null_when_database_is_disabled()
    {
        // Arrange
        var reader = new CollectionDatesReader(CreateSettings(useDatabase: false));

        // Act
        CollectionDates? result = await reader.GetCollectionDates(
            "test-action-id",
            CancellationToken.None
        );

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetCollectionDates_queries_the_database_when_database_is_enabled()
    {
        // Arrange
        var reader = new CollectionDatesReader(CreateSettings(useDatabase: true));

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(() =>
            reader.GetCollectionDates("test-action-id", CancellationToken.None)
        );
    }

    private static IOptionsSnapshot<CensusSettings> CreateSettings(bool useDatabase)
    {
        IOptionsSnapshot<CensusSettings> settings = Substitute.For<
            IOptionsSnapshot<CensusSettings>
        >();

        settings.Value.Returns(new CensusSettings { UseDatabase = useDatabase });

        return settings;
    }
}
