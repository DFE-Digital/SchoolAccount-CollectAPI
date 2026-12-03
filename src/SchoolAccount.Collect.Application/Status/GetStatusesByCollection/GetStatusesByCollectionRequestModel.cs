using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByCollection;

public class GetStatusesByCollectionRequestModel
{
    public required List<OrgDetails> OrgDetails { get; init; } = new();
    public required string CollectionId { get; init; }
}
