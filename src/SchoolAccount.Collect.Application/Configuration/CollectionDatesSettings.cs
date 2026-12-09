namespace SchoolAccount.Collect.Application.Configuration;

public sealed class CollectionDatesSettings
{
    public const string SectionName = "CollectionDates";

    /// <summary>
    /// Reads collection dates from the database. Off by default, so stubbed dates are returned
    /// until the CollectionDates table is available.
    /// </summary>
    public bool UseDatabase { get; init; }
}
