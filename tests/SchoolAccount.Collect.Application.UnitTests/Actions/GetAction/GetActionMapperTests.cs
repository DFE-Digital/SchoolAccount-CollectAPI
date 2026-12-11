using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class GetActionMapperTests
{
    private const string _actionId = "test-action-id";

    private static readonly Uri _guidanceUrl = new(
        "https://example.test/guidance/test-action-id.json"
    );

    // ToTimeline

    [Fact]
    public void Response_contains_open_due_and_closed_phases_in_order()
    {
        // Arrange
        var collectionDates = CreateCollectionDates();

        // Act
        var response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response.Select(phase => phase.Key).ShouldBe(["Open", "Due", "Closed"]);
    }

    [Fact]
    public void Phases_have_the_correct_states()
    {
        // Arrange
        var collectionDates = CreateCollectionDates();

        // Act
        var response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response
            .Select(phase => phase.State)
            .ShouldBe([PhaseState.Open, PhaseState.Open, PhaseState.Close]);
    }

    [Fact]
    public void Phase_dates_keep_the_offset_from_collection_dates()
    {
        // Arrange
        var collectionDates = CreateCollectionDates();

        // Act
        var response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response
            .Select(phase => phase.DateFrom)
            .ShouldBe([
                collectionDates.OpenDate,
                collectionDates.DueDate,
                collectionDates.CloseDate,
            ]);
    }

    [Theory]
    [InlineData(2026, 6, 1, 8, 0, 9, 1)]
    [InlineData(2026, 12, 1, 17, 0, 17, 0)]
    public void Phase_dates_are_anchored_to_london_time(
        int year,
        int month,
        int day,
        int utcHour,
        int utcMinute,
        int expectedLondonHour,
        int expectedOffsetHours
    )
    {
        // Arrange
        var utcDate = new DateTimeOffset(year, month, day, utcHour, utcMinute, 0, TimeSpan.Zero);
        var collectionDates = new CollectionDates
        {
            OpenDate = utcDate,
            DueDate = utcDate.AddDays(1),
            CloseDate = utcDate.AddDays(2),
        };

        // Act
        var response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response[0].DateFrom.ShouldBe(utcDate);
        response[0].DateFrom.Hour.ShouldBe(expectedLondonHour);
        response[0].DateFrom.Offset.ShouldBe(TimeSpan.FromHours(expectedOffsetHours));
    }

    // MapToGetActionResponse

    [Fact]
    public void Response_uses_the_action_id_as_the_action_name()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateCollectionDates(),
            _guidanceUrl
        );

        // Assert
        response.ActionName.ShouldBe(_actionId);
    }

    [Fact]
    public void Response_contains_the_timeline_built_from_collection_dates()
    {
        // Arrange
        var collectionDates = CreateCollectionDates();

        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            collectionDates,
            _guidanceUrl
        );

        // Assert
        response.Timeline.ShouldBe(GetActionMapper.ToTimeline(collectionDates));
    }

    [Fact]
    public void Response_contains_the_guidance_url_when_one_is_given()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateCollectionDates(),
            _guidanceUrl
        );

        // Assert
        response.GuidanceUrl.ShouldBe(_guidanceUrl);
    }

    [Fact]
    public void Response_has_no_guidance_url_when_none_is_given()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateCollectionDates(),
            guidanceUrl: null
        );

        // Assert
        response.GuidanceUrl.ShouldBeNull();
    }

    [Theory]
    [InlineData(1, 2, 3, PhaseState.Upcoming)]
    [InlineData(-1, 2, 3, PhaseState.Open)]
    [InlineData(-2, -1, 3, PhaseState.Open)]
    [InlineData(-3, -2, -1, PhaseState.Close)]
    public void Current_state_is_the_state_of_the_latest_phase_that_has_started(
        int openOffsetDays,
        int dueOffsetDays,
        int closeOffsetDays,
        PhaseState expectedState
    )
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var collectionDates = new CollectionDates
        {
            OpenDate = now.AddDays(openOffsetDays),
            DueDate = now.AddDays(dueOffsetDays),
            CloseDate = now.AddDays(closeOffsetDays),
        };

        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            collectionDates,
            _guidanceUrl
        );

        // Assert
        response.CurrentState.ShouldBe(expectedState);
    }

    [Fact]
    public void Current_state_compares_dates_by_instant_regardless_of_offset()
    {
        // Arrange
        var bst = TimeSpan.FromHours(1);
        var now = DateTimeOffset.UtcNow;

        var collectionDates = new CollectionDates
        {
            OpenDate = now.AddMinutes(-30).ToOffset(bst),
            DueDate = now.AddDays(1).ToOffset(bst),
            CloseDate = now.AddDays(2).ToOffset(bst),
        };

        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            collectionDates,
            _guidanceUrl
        );

        // Assert
        response.CurrentState.ShouldBe(PhaseState.Open);
    }

    private static CollectionDates CreateCollectionDates()
    {
        return new CollectionDates
        {
            OpenDate = new DateTimeOffset(2026, 1, 5, 9, 0, 0, TimeSpan.Zero),
            DueDate = new DateTimeOffset(2026, 2, 10, 17, 0, 0, TimeSpan.Zero),
            CloseDate = new DateTimeOffset(2026, 6, 20, 23, 59, 0, TimeSpan.FromHours(1)),
        };
    }
}
