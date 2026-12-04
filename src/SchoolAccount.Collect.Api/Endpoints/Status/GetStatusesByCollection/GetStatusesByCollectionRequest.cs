using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByCollection;

namespace SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByCollection;

public record GetStatusesByCollectionRequest
{
    [Required]
    [FromBody]
    public GetStatusesByCollectionRequestBody Body { get; init; }

    [Required]
    [FromRoute(Name = "actionId")]
    public string CollectionId { get; init; }

    public GetStatusesByCollectionQuery ToQuery()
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

        var requestModel = new GetStatusesByCollectionRequestModel
        {
            OrgDetails = orgDetails,
            CollectionId = CollectionId,
        };

        return new GetStatusesByCollectionQuery(requestModel);
    }
}
