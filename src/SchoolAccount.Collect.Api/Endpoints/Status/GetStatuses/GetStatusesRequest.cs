using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatuses;

namespace SchoolAccount.Collect.Api.Endpoints.Status.GetStatuses;

public record GetStatusesRequest
{
    [Required]
    [FromBody]
    public string Id { get; init; }

    [Required]
    [FromBody]
    [EmailAddress]
    public string Email { get; init; }

    [Required]
    [FromBody]
    public List<Organisation> Organisations { get; init; }

    [FromRoute]
    public string ServiceId { get; init; }

    public GetStatusesQuery ToQuery()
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

        var requestModel = new GetStatusesRequestModel
        {
            OrgDetails = orgDetails,
            ServiceId = ServiceId,
        };

        return new GetStatusesQuery(requestModel);
    }
}
