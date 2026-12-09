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
            ActionId = censusReturn.CollectionId,
            Statuses = orgDetails.Select(org => MapStatus(org, censusReturn)).ToList(),
        };
    }

    private static OrganisationStatus MapStatus(OrgDetails orgDetails, CensusReturn censusReturn)
    {
        if (string.IsNullOrEmpty(orgDetails.Laestab))
        {
            return new OrganisationStatus
            {
                OrganisationId = orgDetails.Id,
                Status = StatusDescriptions.NotApplicable,
            };
        }

        StatusRow? statusRow = censusReturn.StatusRows.FirstOrDefault(s =>
            s.LAEStab == orgDetails.Laestab
        );

        return new OrganisationStatus
        {
            OrganisationId = orgDetails.Id,
            Status = statusRow is null
                ? StatusDescriptions.Unavailable
                : StatusDescriptions.Get(statusRow.ReturnStatusCode),
            Errors = statusRow?.Errors,
            Queries = statusRow?.Queries,
            UpdatedAt = statusRow?.UpdatedAt,
        };
    }
}
