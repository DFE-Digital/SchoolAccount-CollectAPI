namespace SchoolAccount.Collect.Application.Timeline.GetTimeline;

public class PhaseResponse
{
    public PhaseState State { get; init; }

    public string Label { get; init; }

    public DateTimeOffset DateFrom { get; init; }
}
