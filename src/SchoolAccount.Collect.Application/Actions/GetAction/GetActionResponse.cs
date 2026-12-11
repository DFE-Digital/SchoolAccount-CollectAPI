using System.ComponentModel;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed class GetActionResponse
{
    public required string ActionName { get; init; }

    public required List<Phase> Timeline { get; init; }

    public Uri? GuidanceUrl { get; init; }

    public PhaseState CurrentState { get; init; }

    public bool Interested { get; init; }
}

public sealed record Phase
{
    public string Key { get; init; }

    public PhaseState State { get; init; }

    [Description(
        "When the phase starts, as an ISO 8601 date and time with its Europe/London offset "
            + "(+00:00 in GMT, +01:00 in BST). Display it in Europe/London time."
    )]
    public DateTimeOffset DateFrom { get; init; }
}

public enum PhaseState
{
    Upcoming = 1,
    Familiarisation = 2,
    Open = 3,
    Closed = 4,
}
