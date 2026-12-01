namespace SchoolAccount.Collect.Application.Census.GetCensusActions;

public sealed class CensusActionsResponse
{
    public required ActionStatus Status { get; init; }
    public required LastUpdated LastUpdated { get; init; }
    public IReadOnlyList<ImportantDate> ImportantDates { get; init; } = [];
    public string GuidanceUrl { get; init; }
}

public sealed class ActionStatus
{
    public required string Name { get; init; }
    public required string Label { get; init; }
}

public sealed class LastUpdated
{
    public DateOnly Date { get; init; }
}

public sealed class ImportantDate
{
    public DateOnly Date { get; init; }
    public required string Label { get; init; }
}
