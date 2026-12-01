namespace SchoolAccount.Collect.Application.Timeline.GetTimeline;

public sealed record TimelineResponse
{
    public List<PhaseResponse> Phases { get; init; } = new();
}
