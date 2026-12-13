using System.Globalization;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class ActionTimelineCalculatorTests
{
    private static readonly DateTimeOffset _now = Parse("2026-06-10T12:00:00+00:00");

    [Fact]
    public void Contains_open_due_and_closed_phases_in_order()
    {
        // Act
        var timeline = ActionTimelineCalculator.Calculate(CreateActionDates(), _now);

        // Assert
        timeline
            .Phases.Select(phase => phase.Key)
            .ShouldBe([PhaseKey.Open, PhaseKey.Due, PhaseKey.Closed]);
    }

    [Theory]
    [InlineData(PhaseKey.Open, ActionState.Open)]
    [InlineData(PhaseKey.Due, ActionState.Open)]
    [InlineData(PhaseKey.Closed, ActionState.Closed)]
    public void Each_phase_puts_the_action_into_its_state(PhaseKey key, ActionState expectedState)
    {
        // Act
        var state = ActionTimelineCalculator.GetStateFrom(key);

        // Assert
        state.ShouldBe(expectedState);
    }

    [Fact]
    public void Every_phase_key_has_a_state()
    {
        // Fails when a PhaseKey is added without saying which state it puts the action into.
        foreach (var key in Enum.GetValues<PhaseKey>())
        {
            Should.NotThrow(() => ActionTimelineCalculator.GetStateFrom(key));
        }
    }

    [Fact]
    public void Every_phase_key_is_on_the_timeline()
    {
        // Act
        var timeline = ActionTimelineCalculator.Calculate(CreateActionDates(), _now);

        // Assert
        timeline
            .Phases.Select(phase => phase.Key)
            .ShouldBe(Enum.GetValues<PhaseKey>(), ignoreOrder: true);
    }

    [Fact]
    public void Phase_dates_are_the_stored_action_dates()
    {
        // Act
        var timeline = ActionTimelineCalculator.Calculate(CreateActionDates(), _now);

        // Assert
        // DateTimeOffset equality ignores the offset, so compare the ISO 8601 text.
        timeline
            .Phases.Select(phase => Format(phase.DateFrom))
            .ShouldBe([
                "2026-01-05T09:00:00+00:00",
                "2026-02-10T17:00:00+00:00",
                "2026-06-20T23:59:00+01:00",
            ]);
    }

    [Theory]
    [InlineData(1, 2, 3, ActionState.Upcoming)]
    [InlineData(-1, 2, 3, ActionState.Open)]
    [InlineData(-2, -1, 3, ActionState.Open)]
    [InlineData(-3, -2, -1, ActionState.Closed)]
    public void Current_state_is_the_state_of_the_latest_phase_that_has_started(
        int openOffsetDays,
        int dueOffsetDays,
        int closeOffsetDays,
        ActionState expectedState
    )
    {
        // Arrange
        var actionDates = new ActionDates
        {
            OpenDate = _now.AddDays(openOffsetDays),
            DueDate = _now.AddDays(dueOffsetDays),
            CloseDate = _now.AddDays(closeOffsetDays),
        };

        // Act
        var timeline = ActionTimelineCalculator.Calculate(actionDates, _now);

        // Assert
        timeline.CurrentState.ShouldBe(expectedState);
    }

    // The action opens at 09:00 and closes at 17:00 London time, during BST.
    [Theory]
    [InlineData("2026-06-01T07:59:59+00:00", ActionState.Upcoming)]
    [InlineData("2026-06-01T08:00:00+00:00", ActionState.Open)]
    [InlineData("2026-06-01T08:30:00+00:00", ActionState.Open)]
    [InlineData("2026-06-30T15:59:59+00:00", ActionState.Open)]
    [InlineData("2026-06-30T16:00:00+00:00", ActionState.Closed)]
    [InlineData("2026-06-30T16:30:00+00:00", ActionState.Closed)]
    public void Current_state_changes_at_the_london_time_of_each_phase_during_bst(
        string now,
        ActionState expectedState
    )
    {
        // Arrange
        var actionDates = new ActionDates
        {
            OpenDate = Parse("2026-06-01T09:00:00+01:00"),
            DueDate = Parse("2026-06-15T17:00:00+01:00"),
            CloseDate = Parse("2026-06-30T17:00:00+01:00"),
        };

        // Act
        var timeline = ActionTimelineCalculator.Calculate(actionDates, Parse(now));

        // Assert
        timeline.CurrentState.ShouldBe(expectedState);
    }

    [Fact]
    public void Current_state_compares_dates_by_instant_regardless_of_offset()
    {
        // Arrange
        var bst = TimeSpan.FromHours(1);

        var actionDates = new ActionDates
        {
            OpenDate = _now.AddMinutes(-30).ToOffset(bst),
            DueDate = _now.AddDays(1).ToOffset(bst),
            CloseDate = _now.AddDays(2).ToOffset(bst),
        };

        // Act
        var timeline = ActionTimelineCalculator.Calculate(actionDates, _now);

        // Assert
        timeline.CurrentState.ShouldBe(ActionState.Open);
    }

    [Fact]
    public void Current_state_is_closed_when_the_due_and_close_dates_are_the_same_and_have_passed()
    {
        // Arrange
        var dueAndCloseDate = _now.AddHours(-1);

        var actionDates = new ActionDates
        {
            OpenDate = _now.AddDays(-10),
            DueDate = dueAndCloseDate,
            CloseDate = dueAndCloseDate,
        };

        // Act
        var timeline = ActionTimelineCalculator.Calculate(actionDates, _now);

        // Assert
        timeline.CurrentState.ShouldBe(ActionState.Closed);
    }

    [Fact]
    public void Current_state_is_from_the_most_recently_started_phase_when_dates_are_out_of_order()
    {
        // Arrange
        var actionDates = new ActionDates
        {
            OpenDate = _now.AddDays(-1),
            DueDate = _now.AddDays(1),
            CloseDate = _now.AddDays(-5),
        };

        // Act
        var timeline = ActionTimelineCalculator.Calculate(actionDates, _now);

        // Assert
        timeline.CurrentState.ShouldBe(ActionState.Open);
    }

    private static ActionDates CreateActionDates()
    {
        return new ActionDates
        {
            OpenDate = Parse("2026-01-05T09:00:00+00:00"),
            DueDate = Parse("2026-02-10T17:00:00+00:00"),
            CloseDate = Parse("2026-06-20T23:59:00+01:00"),
        };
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
