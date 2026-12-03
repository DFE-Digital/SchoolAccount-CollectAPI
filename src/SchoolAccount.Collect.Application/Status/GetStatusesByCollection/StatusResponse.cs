namespace SchoolAccount.Collect.Application.Status.GetStatusesByCollection;

public sealed record StatusResponse
{
    public List<OrganisationResponse> Details { get; init; } = new();
}
