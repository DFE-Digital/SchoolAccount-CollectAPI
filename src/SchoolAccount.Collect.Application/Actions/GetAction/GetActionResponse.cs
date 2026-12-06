namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed class GetActionResponse
{
    public required string ActionName { get; init; }
    public required Timeline Timeline { get; init; }
}

public sealed record Timeline
{
    public List<Phase> Phases { get; init; } = [];
}

public class Phase
{
    public string Key { get; init; }

    public PhaseState State { get; init; }

    public DateTimeOffset DateFrom { get; init; }
}

public enum PhaseState
{
    Open = 1,
    Close = 2,
}
