namespace SchoolAccount.Collect.Application.Status.GetStatusesByService;

public sealed record StatusResponse
{
    public List<OrganisationResponse> Details { get; init; } = new();
}
