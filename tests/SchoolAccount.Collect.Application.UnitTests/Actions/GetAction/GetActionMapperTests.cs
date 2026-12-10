using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Helpers;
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
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        List<Phase> response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response.Select(phase => phase.Key).ShouldBe(["Open", "Due", "Closed"]);
    }

    [Fact]
    public void Phases_have_the_correct_states()
    {
        // Arrange
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        List<Phase> response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response
            .Select(phase => phase.State)
            .ShouldBe([PhaseState.Open, PhaseState.Open, PhaseState.Close]);
    }

    [Fact]
    public void Phase_dates_are_mapped_from_collection_dates_in_london_time()
    {
        // Arrange
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        List<Phase> response = GetActionMapper.ToTimeline(collectionDates);

        // Assert
        response
            .Select(phase => phase.DateFrom)
            .ShouldBe([
                collectionDates.OpenDate.ToLondonTime(),
                collectionDates.DueDate.ToLondonTime(),
                collectionDates.CloseDate.ToLondonTime(),
            ]);
    }

    // MapToGetActionResponse

    [Fact]
    public void Response_uses_the_action_id_as_the_action_name()
    {
        // Act
        GetActionResponse response = GetActionMapper.MapToGetActionResponse(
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
        CollectionDates collectionDates = CreateCollectionDates();

        // Act
        GetActionResponse response = GetActionMapper.MapToGetActionResponse(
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
        GetActionResponse response = GetActionMapper.MapToGetActionResponse(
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
        GetActionResponse response = GetActionMapper.MapToGetActionResponse(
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
        DateTime now = DateTime.UtcNow;

        CollectionDates collectionDates = new()
        {
            OpenDate = now.AddDays(openOffsetDays),
            DueDate = now.AddDays(dueOffsetDays),
            CloseDate = now.AddDays(closeOffsetDays),
        };

        // Act
        GetActionResponse response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            collectionDates,
            _guidanceUrl
        );

        // Assert
        response.CurrentState.ShouldBe(expectedState);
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
