namespace SchoolAccount.Collect.Application.Actions.GetAction;

/// <summary>
/// The phases of an action in timeline order, and the state the action is in now.
/// </summary>
public sealed record ActionTimeline(IReadOnlyList<TimelinePhase> Phases, ActionState CurrentState);

public sealed record TimelinePhase(PhaseKey Key, DateTimeOffset DateFrom);
