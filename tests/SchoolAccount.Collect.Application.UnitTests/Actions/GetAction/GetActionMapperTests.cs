using System.Globalization;
using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class GetActionMapperTests
{
    private const string _actionId = "test-action-id";

    private static readonly Uri _guidanceUrl = new(
        "https://example.test/guidance/test-action-id.json"
    );

    [Fact]
    public void Uses_the_action_id_as_the_action_name()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateTimeline(),
            _guidanceUrl,
            interested: true
        );

        // Assert
        response.ActionName.ShouldBe(_actionId);
    }

    [Fact]
    public void Contains_the_phases_from_the_timeline_in_order()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateTimeline(),
            _guidanceUrl,
            interested: true
        );

        // Assert
        response
            .Timeline.Select(phase => (phase.Key, phase.State))
            .ShouldBe([
                ("Open", PhaseState.Open),
                ("Due", PhaseState.Open),
                ("Closed", PhaseState.Closed),
            ]);
    }

    [Theory]
    [InlineData(PhaseState.Upcoming)]
    [InlineData(PhaseState.Open)]
    [InlineData(PhaseState.Closed)]
    public void Uses_the_current_state_from_the_timeline(PhaseState currentState)
    {
        // Arrange
        var timeline = CreateTimeline() with
        {
            CurrentState = currentState,
        };

        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            timeline,
            _guidanceUrl,
            interested: true
        );

        // Assert
        response.CurrentState.ShouldBe(currentState);
    }

    [Theory]
    [InlineData("2026-06-01T08:00:00+00:00", "2026-06-01T09:00:00+01:00")]
    [InlineData("2026-12-01T17:00:00+00:00", "2026-12-01T17:00:00+00:00")]
    [InlineData("2026-06-01T12:30:00+05:30", "2026-06-01T08:00:00+01:00")]
    [InlineData("2026-03-29T00:59:00+00:00", "2026-03-29T00:59:00+00:00")]
    [InlineData("2026-03-29T01:00:00+00:00", "2026-03-29T02:00:00+01:00")]
    [InlineData("2026-10-25T00:30:00+00:00", "2026-10-25T01:30:00+01:00")]
    [InlineData("2026-10-25T01:30:00+00:00", "2026-10-25T01:30:00+00:00")]
    public void Phase_dates_are_anchored_to_london_time(string storedDate, string expectedDate)
    {
        // Arrange
        var timeline = new ActionTimeline(
            [new TimelinePhase("Open", PhaseState.Open, Parse(storedDate))],
            PhaseState.Open
        );

        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            timeline,
            _guidanceUrl,
            interested: true
        );

        // Assert
        Format(response.Timeline.ShouldHaveSingleItem().DateFrom).ShouldBe(expectedDate);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Uses_the_given_interested_flag(bool interested)
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateTimeline(),
            _guidanceUrl,
            interested
        );

        // Assert
        response.Interested.ShouldBe(interested);
    }

    [Fact]
    public void Contains_the_guidance_url_when_one_is_given()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateTimeline(),
            _guidanceUrl,
            interested: true
        );

        // Assert
        response.GuidanceUrl.ShouldBe(_guidanceUrl);
    }

    [Fact]
    public void Has_no_guidance_url_when_none_is_given()
    {
        // Act
        var response = GetActionMapper.MapToGetActionResponse(
            _actionId,
            CreateTimeline(),
            guidanceUrl: null,
            interested: true
        );

        // Assert
        response.GuidanceUrl.ShouldBeNull();
    }

    private static ActionTimeline CreateTimeline()
    {
        return new ActionTimeline(
            [
                new TimelinePhase("Open", PhaseState.Open, Parse("2026-01-05T09:00:00+00:00")),
                new TimelinePhase("Due", PhaseState.Open, Parse("2026-02-10T17:00:00+00:00")),
                new TimelinePhase("Closed", PhaseState.Closed, Parse("2026-06-20T23:59:00+01:00")),
            ],
            PhaseState.Open
        );
    }

    private static DateTimeOffset Parse(string value)
    {
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }

    private static string Format(DateTimeOffset value)
    {
        return value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
    }
}
