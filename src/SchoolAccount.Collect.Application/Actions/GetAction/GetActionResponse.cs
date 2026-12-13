using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed class GetActionResponse
{
    public required string ActionName { get; init; }

    public required List<Phase> Timeline { get; init; }

    public Uri? GuidanceUrl { get; init; }

    public ActionState CurrentState { get; init; }

    public bool Interested { get; init; }
}

public sealed record Phase
{
    public required PhaseKey Key { get; init; }

    [Description(
        "When the phase starts, as an ISO 8601 date and time with its Europe/London offset "
            + "(+00:00 in GMT, +01:00 in BST). Display it in Europe/London time."
    )]
    public DateTimeOffset DateFrom { get; init; }
}

/// <summary>
/// A milestone on an action's timeline. The set is fixed; the web front end uses it to decide
/// where and how each phase is shown.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<PhaseKey>))]
public enum PhaseKey
{
    Open,
    Due,
    Closed,
}

/// <summary>
/// The condition an action is in now, worked out from the milestone that started most recently.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ActionState>))]
public enum ActionState
{
    Upcoming,
    Familiarisation,
    Open,
    Closed,
}
