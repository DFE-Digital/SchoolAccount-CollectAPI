namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public sealed record PhaseResponse
{
    public string Key { get; init; }

    public PhaseState State { get; init; }

    public DateTimeOffset DateFrom { get; init; }
}
