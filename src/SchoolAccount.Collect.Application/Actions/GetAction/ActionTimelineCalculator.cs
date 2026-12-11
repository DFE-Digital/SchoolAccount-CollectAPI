using SchoolAccount.Collect.Application.Abstractions.Data;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

/// <summary>
/// Works out an action's phases from its dates, and which phase it is in at a given time.
/// </summary>
public static class ActionTimelineCalculator
{
    public static ActionTimeline Calculate(ActionDates actionDates, DateTimeOffset now)
    {
        List<TimelinePhase> phases =
        [
            new("Open", PhaseState.Open, actionDates.OpenDate),
            new("Due", PhaseState.Open, actionDates.DueDate),
            new("Closed", PhaseState.Closed, actionDates.CloseDate),
        ];

        return new ActionTimeline(phases, GetCurrentState(phases, now));
    }

    /// <summary>
    /// The state of the phase that started most recently. When two phases start at the same
    /// moment, the later one in the timeline wins.
    /// </summary>
    private static PhaseState GetCurrentState(List<TimelinePhase> phases, DateTimeOffset now)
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

        return currentPhase?.State ?? PhaseState.Upcoming;
    }
}
