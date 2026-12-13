using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Api.Endpoints.Shared;
using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;

public class GetActionRequest
{
    [FromRoute]
    [Required]
    public string ActionId { get; init; }

    [FromBody]
    public User User { get; init; }

    public GetActionQuery ToQuery()
    {
        return new GetActionQuery(ActionId, User.ToUserDetails());
    }
}
