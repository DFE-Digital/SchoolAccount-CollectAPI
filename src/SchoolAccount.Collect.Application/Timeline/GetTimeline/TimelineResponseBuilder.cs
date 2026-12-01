using SchoolAccount.Collect.Application.Helpers;

namespace SchoolAccount.Collect.Application.Timeline.GetTimeline;

public class TimelineResponseBuilder()
{
    public TimelineResponse BuildResponse(List<CollectionDate> collectionDates)
    {
        return new TimelineResponse
        {
            Phases = collectionDates.Select(BuildPhaseResponse).ToList(),
        };
    }

    private PhaseResponse BuildPhaseResponse(CollectionDate collectionDate)
    {
        return new PhaseResponse
        {
            State = collectionDate.PhaseState,
            DateFrom = collectionDate.DateFrom.ToLondonTime(),
            Label = collectionDate.Label,
        };
    }
}
