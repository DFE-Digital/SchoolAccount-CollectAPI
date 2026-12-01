using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByService;

namespace SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByService;

public record GetStatusesByServiceRequest
{
    [Required]
    [FromBody]
    public GetStatusesByServiceRequestBody Body { get; init; }

    [Required]
    [FromRoute]
    public string ServiceId { get; init; }

    public GetStatusesByServiceQuery ToQuery()
    {
        var orgDetails = Body
            .Organisations.Select(x => new OrgDetails
            {
                Id = x.Id,
                Name = x.Name,
                CategoryId = x.Category.Id,
                Ukprn = x.Ukprn,
                LocalAuthorityCode = x.LocalAuthority?.Code,
                EstablishmentNumber = x.EstablishmentNumber,
            })
            .ToList();

        var requestModel = new GetStatusesByServiceRequestModel
        {
            OrgDetails = orgDetails,
            ServiceId = ServiceId,
        };

        return new GetStatusesByServiceQuery(requestModel);
    }
}
