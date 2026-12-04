using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public class GetStatusesByActionRequestModel
{
    public required List<OrgDetails> OrgDetails { get; init; } = new();
    public required string ActionId { get; init; }
}
