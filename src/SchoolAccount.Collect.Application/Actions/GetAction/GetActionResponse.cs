namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed class GetActionResponse
{
    public required string ActionName { get; init; }
    public required List<Phase> Timeline { get; init; }
    public Uri? GuidanceUrl { get; init; }
}

public sealed record Phase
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
