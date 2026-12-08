namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public sealed record StatusResponse
{
    public required string ActionId { get; init; }
    public List<OrganisationStatus> Statuses { get; init; } = [];
}

public sealed record OrganisationStatus
{
    public required string OrganisationId { get; init; }
    public required string Status { get; init; }
    public int? Errors { get; init; }
    public int? Queries { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
