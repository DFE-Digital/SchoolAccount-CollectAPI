using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public static class TimelineMapper
{
    public static Timeline Map(CollectionDates collectionDates)
    {
        return new Timeline
        {
            Phases =
            [
                MapPhase("Open", collectionDates.OpenDate, PhaseState.Open),
                MapPhase("Due", collectionDates.DueDate, PhaseState.Open),
                MapPhase("Closed", collectionDates.CloseDate, PhaseState.Close),
            ],
        };
    }

    private static Phase MapPhase(string key, DateTime dateFrom, PhaseState state)
    {
        return new Phase
        {
            Key = key,
            State = state,
            DateFrom = dateFrom.ToLondonTime(),
        };
    }
}
