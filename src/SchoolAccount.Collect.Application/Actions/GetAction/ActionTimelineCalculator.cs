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
    /// The state of the last phase, in timeline order, that has started. When two phases start
    /// at the same moment, the later one in the timeline wins.
    /// </summary>
    private static PhaseState GetCurrentState(List<TimelinePhase> phases, DateTimeOffset now)
    {
        var currentPhase = phases.LastOrDefault(phase => phase.DateFrom <= now);

        return currentPhase?.State ?? PhaseState.Upcoming;
    }
}
