namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public sealed record StatusResponse
{
    public List<OrganisationStatus> Details { get; init; } = [];
}

public sealed record OrganisationStatus
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string CategoryId { get; init; }
    public string Ukprn { get; init; }
    public string Laestab { get; init; }
    public bool Interesting { get; init; }
    public List<ActionStatus> Actions { get; init; } = [];
}

public class ActionStatus
{
    public string Id { get; init; }
    public string Status { get; init; }
    public int? Errors { get; init; }
    public int? Queries { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
