using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public static class GetActionMapper
{
    public static GetActionResponse MapToGetActionResponse(
        string actionId,
        CollectionDates collectionDates,
        Uri? guidanceUrl
    )
    {
        List<Phase> timeline = ToTimeline(collectionDates);

        DateTimeOffset currentTime = DateTime.UtcNow.ToLondonTime();

        return new GetActionResponse
        {
            ActionName = actionId,
            Timeline = timeline,
            GuidanceUrl = guidanceUrl,
            CurrentState = GetCurrentState(timeline, currentTime),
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

    private static Phase ToPhase(string key, DateTime dateFrom, PhaseState state)
    {
        return new Phase
        {
            Key = key,
            State = state,
            DateFrom = dateFrom.ToLondonTime(),
        };
    }

    private static PhaseState GetCurrentState(List<Phase> timeline, DateTimeOffset now)
    {
        Phase? currentPhase = timeline
            .Where(phase => phase.DateFrom <= now)
            .MaxBy(phase => phase.DateFrom);

        return currentPhase?.State ?? PhaseState.Upcoming;
    }
}
