using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByAction;

namespace SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByAction;

public record GetStatusesByActionRequest
{
    [Required]
    [FromBody]
    public GetStatusesByActionRequestBody Body { get; init; }

    [Required]
    [FromRoute]
    public string ActionId { get; init; }

    public GetStatusesByActionQuery ToQuery()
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

        var requestModel = new GetStatusesByActionRequestModel
        {
            OrgDetails = orgDetails,
            ActionId = ActionId,
        };

        return new GetStatusesByActionQuery(requestModel);
    }
}
