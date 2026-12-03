using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;

public class GetActionRequest
{
    [FromRoute]
    [Required]
    public string ActionId { get; init; }

    public GetActionQuery ToQuery()
    {
        var requestModel = new GetActionRequestModel { ActionId = ActionId };

        return new GetActionQuery(requestModel);
    }
}
