using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public class TimelineResponseBuilder
{
    public TimelineResponse BuildResponse(CollectionDates collectionDates)
    {
        return new TimelineResponse
        {
            Phases =
            [
                BuildPhaseResponse("Open", collectionDates.OpenDate, PhaseState.Open),
                BuildPhaseResponse("Due", collectionDates.DueDate, PhaseState.Open),
                BuildPhaseResponse("Closed", collectionDates.CloseDate, PhaseState.Close),
            ],
        };
    }

    private PhaseResponse BuildPhaseResponse(string label, DateTime dateFrom, PhaseState state)
    {
        return new PhaseResponse
        {
            State = state,
            DateFrom = dateFrom.ToLondonTime(),
            Label = label,
        };
    }
}
