using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public class TimelineResponseBuilder
{
    public List<PhaseResponse> BuildResponse(CollectionDates collectionDates)
    {
        return
        [
            BuildPhaseResponse("Open", collectionDates.OpenDate, PhaseState.Open),
            BuildPhaseResponse("Due", collectionDates.DueDate, PhaseState.Open),
            BuildPhaseResponse("Closed", collectionDates.CloseDate, PhaseState.Close),
        ];
    }

    private PhaseResponse BuildPhaseResponse(string key, DateTime dateFrom, PhaseState state)
    {
        return new PhaseResponse
        {
            Key = key,
            State = state,
            DateFrom = dateFrom.ToLondonTime(),
        };
    }
}
