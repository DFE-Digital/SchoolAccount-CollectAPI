using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public static class TimelineMapper
{
    public static TimelineResponse Map(CollectionDates collectionDates)
    {
        return new TimelineResponse
        {
            Phases =
            [
                MapPhase("Open", collectionDates.OpenDate, PhaseState.Open),
                MapPhase("Due", collectionDates.DueDate, PhaseState.Open),
                MapPhase("Closed", collectionDates.CloseDate, PhaseState.Close),
            ],
        };
    }

    private static PhaseResponse MapPhase(string key, DateTime dateFrom, PhaseState state)
    {
        return new PhaseResponse
        {
            Key = key,
            State = state,
            DateFrom = dateFrom.ToLondonTime(),
        };
    }
}
