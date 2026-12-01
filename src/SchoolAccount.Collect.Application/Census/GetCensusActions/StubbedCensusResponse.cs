using System.Diagnostics.CodeAnalysis;
using SchoolAccount.Collect.Application.Status.GetStatuses;

namespace SchoolAccount.Collect.Application.Census.GetCensusActions;

[SuppressMessage("Minor Code Smell", "S1075:URIs should not be hardcoded")]
public static class StubbedCensusResponse
{
    public static CensusActionsResponse Create(string guidance, int? statusCode = null)
    {
        return new CensusActionsResponse
        {
            Status = statusCode is null
                ? new ActionStatus { Name = "unavailable", Label = "Unavailable" }
                : new ActionStatus
                {
                    Name = ReturnStatusMapper.GetStatusName(statusCode.Value),
                    Label = ReturnStatusMapper.GetStatusDescription(statusCode.Value),
                },
            LastUpdated = new LastUpdated { Date = new DateOnly(2026, 8, 26) },
            ImportantDates =
            [
                new ImportantDate { Date = new DateOnly(2026, 10, 1), Label = "Census day" },
                new ImportantDate { Date = new DateOnly(2026, 10, 28), Label = "Return due" },
            ],
            GuidanceUrl = guidance,
        };
    }
}
