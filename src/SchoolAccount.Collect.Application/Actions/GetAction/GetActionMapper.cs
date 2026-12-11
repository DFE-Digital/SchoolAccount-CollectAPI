using SchoolAccount.Collect.Application.Abstractions.Data;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public static class GetActionMapper
{
    private static readonly TimeZoneInfo _londonTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
        "Europe/London"
    );

    public static GetActionResponse MapToGetActionResponse(
        string actionId,
        CollectionDates collectionDates,
        Uri? guidanceUrl,
        DateTimeOffset now
    )
    {
        var timeline = ToTimeline(collectionDates);

        return new GetActionResponse
        {
            ActionName = actionId,
            Timeline = timeline,
            GuidanceUrl = guidanceUrl,
            CurrentState = GetCurrentState(timeline, now),
        };
    }

    public static List<Phase> ToTimeline(CollectionDates collectionDates)
    {
        return
        [
            ToPhase("Open", collectionDates.OpenDate, PhaseState.Open),
            ToPhase("Due", collectionDates.DueDate, PhaseState.Open),
            ToPhase("Closed", collectionDates.CloseDate, PhaseState.Close),
        ];
    }

    /// <summary>
    /// Anchors each date to Europe/London, so the response always carries the London offset (GMT or
    /// BST) for that date, whatever offset it was stored with.
    /// </summary>
    private static Phase ToPhase(string key, DateTimeOffset dateFrom, PhaseState state)
    {
        return new Phase
        {
            Key = key,
            State = state,
            DateFrom = TimeZoneInfo.ConvertTime(dateFrom, _londonTimeZone),
        };
    }

    private static PhaseState GetCurrentState(List<Phase> timeline, DateTimeOffset now)
    {
        var currentPhase = timeline
            .Where(phase => phase.DateFrom <= now)
            .MaxBy(phase => phase.DateFrom);

        return currentPhase?.State ?? PhaseState.Upcoming;
    }
}
