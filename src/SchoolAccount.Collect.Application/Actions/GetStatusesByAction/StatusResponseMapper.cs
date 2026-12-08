using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public static class StatusResponseMapper
{
    public static StatusResponse Map(
        IReadOnlyList<OrgDetails> orgDetails,
        CensusReturn censusReturn
    )
    {
        return new StatusResponse
        {
            Details = orgDetails.Select(org => MapOrganisation(org, censusReturn)).ToList(),
        };
    }

    private static OrganisationStatus MapOrganisation(
        OrgDetails orgDetails,
        CensusReturn censusReturn
    )
    {
        bool interesting = !string.IsNullOrEmpty(orgDetails.Laestab);
        return new OrganisationStatus
        {
            Id = orgDetails.Id,
            Name = orgDetails.Name,
            CategoryId = orgDetails.CategoryId,
            Ukprn = orgDetails.Ukprn,
            Laestab = orgDetails.Laestab,
            Interesting = interesting,
            Actions = interesting ? MapActions(orgDetails.Laestab, censusReturn) : [],
        };
    }

    private static List<ActionStatus> MapActions(string laestab, CensusReturn censusReturn)
    {
        StatusRow? statusRow = censusReturn.StatusRows.FirstOrDefault(s => s.LAEStab == laestab);
        return
        [
            new ActionStatus
            {
                Id = censusReturn.CollectionId,
                Status = statusRow is null
                    ? StatusDescriptions.Unavailable
                    : StatusDescriptions.Get(statusRow.ReturnStatusCode),
                Errors = statusRow?.Errors,
                Queries = statusRow?.Queries,
                UpdatedAt = statusRow?.UpdatedAt,
            },
        ];
    }
}
