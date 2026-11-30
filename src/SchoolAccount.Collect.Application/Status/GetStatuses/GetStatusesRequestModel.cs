using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Status.GetStatuses;

public class GetStatusesRequestModel
{
    public required List<OrgDetails> OrgDetails { get; init; } = new();
    public required string ServiceId { get; init; }
}
