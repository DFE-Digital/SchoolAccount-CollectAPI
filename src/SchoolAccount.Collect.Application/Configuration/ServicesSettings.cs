namespace SchoolAccount.Collect.Application.Configuration;

public class ServicesSettings
{
    public const string SectionName = "Services";

    public List<Service> Services { get; init; }
}

public class Service
{
    public string Id { get; init; }
    public bool UseDatabase { get; init; }
    public string ConnectionString { get; init; }
    public string DisplayName { get; init; }
    public string GuidanceUrl { get; init; }
}
