using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Infrastructure.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Infrastructure.UnitTests.Actions.GetAction;

public class StubCollectionDatesReaderTests
{
    private readonly StubCollectionDatesReader _reader = new();

    [Theory]
    [InlineData("SchoolCensus2026_Autumn")]
    [InlineData("any-other-action")]
    public async Task Returns_collection_dates_for_any_action(string actionId)
    {
        // Act
        CollectionDates? collectionDates = await _reader.GetCollectionDates(
            actionId,
            TestContext.Current.CancellationToken
        );

        // Assert
        collectionDates.ShouldNotBeNull();
    }

    [Fact]
    public async Task Returns_dates_in_timeline_order()
    {
        // Act
        CollectionDates? collectionDates = await _reader.GetCollectionDates(
            "SchoolCensus2026_Autumn",
            TestContext.Current.CancellationToken
        );

        // Assert
        collectionDates.ShouldNotBeNull();
        collectionDates.OpenDate.ShouldBeLessThan(collectionDates.DueDate);
        collectionDates.DueDate.ShouldBeLessThan(collectionDates.CloseDate);
    }
}
