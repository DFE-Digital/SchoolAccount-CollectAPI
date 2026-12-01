namespace SchoolAccount.Collect.Application.Configuration;

public class ServicesSettings
{
    public const string SectionName = "Services";

    public IReadOnlyList<Service> Services { get; init; }
}

public class Service
{
    public string Id { get; init; }
    public string ConnectionString { get; init; }
    public string DisplayName { get; init; }
    public string GuidanceUrl { get; init; }
}
