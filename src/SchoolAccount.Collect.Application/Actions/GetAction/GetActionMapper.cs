namespace SchoolAccount.Collect.Application.Actions.GetAction;

public static class GetActionMapper
{
    private static readonly TimeZoneInfo _londonTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
        "Europe/London"
    );

    public static GetActionResponse MapToGetActionResponse(
        string actionId,
        ActionTimeline timeline,
        Uri? guidanceUrl,
        bool interested
    )
    {
        return new GetActionResponse
        {
            ActionName = actionId,
            Timeline = timeline.Phases.Select(ToPhase).ToList(),
            GuidanceUrl = guidanceUrl,
            CurrentState = timeline.CurrentState,
            Interested = interested,
        };
    }

    /// <summary>
    /// Anchors each date to Europe/London, so the response always carries the London offset (GMT or
    /// BST) for that date, whatever offset it was stored with.
    /// </summary>
    private static Phase ToPhase(TimelinePhase phase)
    {
        return new Phase
        {
            Key = phase.Key,
            State = phase.State,
            DateFrom = TimeZoneInfo.ConvertTime(phase.DateFrom, _londonTimeZone),
        };
    }
}
