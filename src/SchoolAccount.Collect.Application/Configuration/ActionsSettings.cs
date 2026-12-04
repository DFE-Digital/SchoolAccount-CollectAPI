namespace SchoolAccount.Collect.Application.Configuration;

public class ActionsSettings
{
    public const string SectionName = "Actions";

    public IReadOnlyList<ActionDefinition> Actions { get; set; } = [];
}

public class ActionDefinition
{
    public string Id { get; init; }
    public string DisplayName { get; init; }
    public string GuidanceUrl { get; init; }
}
