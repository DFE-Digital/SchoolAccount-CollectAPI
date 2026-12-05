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
    public List<Action> Actions { get; init; } = [];
}

public class Action
{
    public string Id { get; init; }
    public string Name { get; init; }
    public Status Status { get; init; }
    public int? Errors { get; init; }
    public int? Queries { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public Uri? GuidanceUrl { get; init; }
}

public class Status
{
    public string Name { get; init; }
}
