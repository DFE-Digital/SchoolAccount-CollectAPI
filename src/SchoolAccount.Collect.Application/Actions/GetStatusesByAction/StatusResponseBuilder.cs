using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public class StatusResponseBuilder(CensusReturn censusReturn, Uri? guidanceUrl)
{
    public StatusResponse BuildResponse(IReadOnlyList<OrgDetails> orgDetails)
    {
        return new StatusResponse
        {
            Details = orgDetails.Select(CreateOrganisationResponse).ToList(),
        };
    }

    private OrganisationResponse CreateOrganisationResponse(OrgDetails orgDetails)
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
            Actions = interesting ? GetActions(orgDetails.Laestab) : [],
        };
    }

    private List<Action> GetActions(string laestab)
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
