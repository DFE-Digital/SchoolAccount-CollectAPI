using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByService;

public class GetStatusesByServiceRequestModel
{
    public required List<OrgDetails> OrgDetails { get; init; } = new();
    public required string ServiceId { get; init; }
}
