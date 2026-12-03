namespace SchoolAccount.Collect.Application.Configuration;

public class CollectionsSettings
{
    public const string SectionName = "Collections";

    public IReadOnlyList<Collection> Collections { get; set; } = [];
}

public class Collection
{
    public string Id { get; init; }
    public string DisplayName { get; init; }
    public string GuidanceUrl { get; init; }
}
