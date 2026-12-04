using System.ComponentModel.DataAnnotations;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetStatusesByAction;

public record GetStatusesByActionRequest
{
    [Required]
    public string Id { get; init; }

    [Required]
    [EmailAddress]
    public string Email { get; init; }

    [Required]
    public List<Organisation> Organisations { get; init; }

    public GetStatusesByActionQuery ToQuery(string actionId)
    {
        var orgDetails = Organisations
            .Select(x => new OrgDetails
            {
                Id = x.Id,
                Name = x.Name,
                CategoryId = x.Category.Id,
                Ukprn = x.Ukprn,
                LocalAuthorityCode = x.LocalAuthority?.Code,
                EstablishmentNumber = x.EstablishmentNumber,
            })
            .ToList();

        return new GetStatusesByActionQuery(actionId, orgDetails);
    }
}
