using SchoolAccount.Collect.Application.Abstractions.Data;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

/// <summary>
/// Works out an action's phases from its dates, and which state it is in at a given time.
/// </summary>
public static class ActionTimelineCalculator
{
    public static ActionTimeline Calculate(ActionDates actionDates, DateTimeOffset now)
    {
        List<TimelinePhase> phases =
        [
            new(PhaseKey.Open, actionDates.OpenDate),
            new(PhaseKey.Due, actionDates.DueDate),
            new(PhaseKey.Closed, actionDates.CloseDate),
        ];

        return new ActionTimeline(phases, GetCurrentState(phases, now));
    }

    /// <summary>
    /// The state the action enters when a phase starts. Passing the due date does not close the
    /// action: it stays open until the close date.
    /// </summary>
    internal static ActionState GetStateFrom(PhaseKey key)
    {
        return key switch
        {
            PhaseKey.Open => ActionState.Open,
            PhaseKey.Due => ActionState.Open,
            PhaseKey.Closed => ActionState.Closed,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown phase."),
        };
    }

    /// <summary>
    /// The state from the phase that started most recently. When two phases start at the same
    /// moment, the later one in the timeline wins. Before any phase starts, the action is upcoming.
    /// </summary>
    private static ActionState GetCurrentState(List<TimelinePhase> phases, DateTimeOffset now)
    {
        TimelinePhase? currentPhase = null;

        foreach (var phase in phases)
        {
            var hasStarted = phase.DateFrom <= now;
            var startedLater = currentPhase is null || phase.DateFrom >= currentPhase.DateFrom;

            if (hasStarted && startedLater)
            {
                currentPhase = phase;
            }
        }

        return currentPhase is null ? ActionState.Upcoming : GetStateFrom(currentPhase.Key);
    }
}
