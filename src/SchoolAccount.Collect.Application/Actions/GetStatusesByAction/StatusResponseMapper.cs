using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public static class StatusResponseMapper
{
    public static StatusResponse Map(
        IReadOnlyList<OrgDetails> orgDetails,
        CensusReturn censusReturn,
        Uri? guidanceUrl
    )
    {
        return new StatusResponse
        {
            Details = orgDetails
                .Select(org => MapOrganisation(org, censusReturn, guidanceUrl))
                .ToList(),
        };
    }

    private static OrganisationResponse MapOrganisation(
        OrgDetails orgDetails,
        CensusReturn censusReturn,
        Uri? guidanceUrl
    )
    {
        bool interesting = !string.IsNullOrEmpty(orgDetails.Laestab);
        return new OrganisationResponse
        {
            Id = orgDetails.Id,
            Name = orgDetails.Name,
            CategoryId = orgDetails.CategoryId,
            Ukprn = orgDetails.Ukprn,
            Laestab = orgDetails.Laestab,
            Interesting = interesting,
            Actions = interesting ? MapActions(orgDetails.Laestab, censusReturn, guidanceUrl) : [],
        };
    }

    private static List<Action> MapActions(
        string laestab,
        CensusReturn censusReturn,
        Uri? guidanceUrl
    )
    {
        StatusRow? statusRow = censusReturn.StatusRows.FirstOrDefault(s => s.LAEStab == laestab);
        return
        [
            new Action
            {
                Id = censusReturn.CollectionId,
                Name = censusReturn.CollectionName,
                Status = new Status
                {
                    Name = statusRow is null
                        ? ReturnStatusMapper.Unavailable
                        : ReturnStatusMapper.GetStatusDescription(statusRow.ReturnStatusCode),
                },
                Errors = statusRow?.Errors,
                Queries = statusRow?.Queries,
                UpdatedAt = statusRow?.UpdatedAt,
                GuidanceUrl = guidanceUrl,
            },
        ];
    }
}
