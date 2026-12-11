namespace SchoolAccount.Collect.Application.Actions.GetAction;

/// <summary>
/// The phases of an action in timeline order, and the state the action is in now.
/// </summary>
public sealed record ActionTimeline(IReadOnlyList<TimelinePhase> Phases, PhaseState CurrentState)
{
    /// <summary>
    /// The timeline of an action that has no dates: no phases, and not started.
    /// </summary>
    public static ActionTimeline Empty { get; } = new([], PhaseState.Upcoming);
}

public sealed record TimelinePhase(string Key, PhaseState State, DateTimeOffset DateFrom);
