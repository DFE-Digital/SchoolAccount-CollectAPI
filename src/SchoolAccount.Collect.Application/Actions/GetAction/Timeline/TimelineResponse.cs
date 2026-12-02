namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public sealed record TimelineResponse
{
    public List<PhaseResponse> Phases { get; init; } = new();
}

public class PhaseResponse
{
    public PhaseState State { get; init; }

    public string Label { get; init; }

    public DateTimeOffset DateFrom { get; init; }
}
