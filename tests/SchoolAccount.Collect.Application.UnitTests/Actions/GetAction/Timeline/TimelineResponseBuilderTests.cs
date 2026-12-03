using SchoolAccount.Collect.Application.Actions.GetAction.Timeline;
using SchoolAccount.Collect.Application.Helpers;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction.Timeline;

public class TimelineResponseBuilderTests
{
    private readonly TimelineResponseBuilder _builder = new();

    [Fact]
    public void Response_contains_open_due_and_closed_phases_in_order()
    {
        // Arrange
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        TimelineResponse response = _builder.BuildResponse(collectionDates);

        // Assert
        response.Phases.Select(phase => phase.Label).ShouldBe(["Open", "Due", "Closed"]);
    }

    [Fact]
    public void Phases_have_the_correct_states()
    {
        // Arrange
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        TimelineResponse response = _builder.BuildResponse(collectionDates);

        // Assert
        response
            .Phases.Select(phase => phase.State)
            .ShouldBe([PhaseState.Open, PhaseState.Open, PhaseState.Close]);
    }

    [Fact]
    public void Phase_dates_are_mapped_from_collection_dates_in_london_time()
    {
        // Arrange
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        TimelineResponse response = _builder.BuildResponse(collectionDates);

        // Assert
        response.Phases[0].DateFrom.ShouldBe(collectionDates.OpenDate.ToLondonTime());
        response.Phases[1].DateFrom.ShouldBe(collectionDates.DueDate.ToLondonTime());
        response.Phases[2].DateFrom.ShouldBe(collectionDates.CloseDate.ToLondonTime());
    }

    [Theory]
    [InlineData(1, 12)] // January: GMT, London is UTC+0
    [InlineData(7, 13)] // July: BST, London is UTC+1
    public void Phase_dates_account_for_british_summer_time(int month, int expectedLondonHour)
    {
        // Arrange
        var utcDate = new DateTime(2026, month, 15, 12, 0, 0, DateTimeKind.Utc);
        var collectionDates = new CollectionDates
        {
            OpenDate = utcDate,
            DueDate = utcDate,
            CloseDate = utcDate,
        };

        // Act
        TimelineResponse response = _builder.BuildResponse(collectionDates);

        // Assert
        response.Phases.ShouldAllBe(phase => phase.DateFrom.Hour == expectedLondonHour);
    }

    private static CollectionDates CreateCollectionDates()
    {
        return new CollectionDates
        {
            OpenDate = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc),
            DueDate = new DateTime(2026, 2, 10, 17, 0, 0, DateTimeKind.Utc),
            CloseDate = new DateTime(2026, 3, 20, 23, 59, 0, DateTimeKind.Utc),
        };
    }
}
