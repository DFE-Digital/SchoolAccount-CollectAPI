namespace SchoolAccount.Collect.Application.Status.GetStatusesByAction;

public sealed record StatusResponse
{
    public List<OrganisationResponse> Details { get; init; } = new();
}
