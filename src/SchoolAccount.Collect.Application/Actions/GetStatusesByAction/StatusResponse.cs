namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public sealed record StatusResponse
{
    public List<OrganisationResponse> Details { get; init; } = new();
}
