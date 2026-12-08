namespace SchoolAccount.Collect.Application.Configuration;

public sealed class CollectionDatesSettings
{
    public const string SectionName = "CollectionDates";

    /// <summary>
    /// Returns stubbed collection dates instead of reading them from the database, until the
    /// CollectionDates table is available.
    /// </summary>
    public bool UseStub { get; init; }
}
