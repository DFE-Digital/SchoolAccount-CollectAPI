namespace SchoolAccount.Collect.Application.Configuration;

public class ActionsSettings
{
    public const string SectionName = "Actions";

    public IReadOnlyList<ActionDefinition> Definitions { get; init; } = [];
}

public class ActionDefinition
{
    public string Id { get; init; }
    public string DisplayName { get; init; }
    public string GuidanceUrl { get; init; }
}
