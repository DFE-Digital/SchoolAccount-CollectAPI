namespace SchoolAccount.Collect.Application.Actions.GetAction;

/// <summary>
/// Collection dates as stored in the CollectStateLedger database, with the Europe/London offset
/// (GMT or BST) for each date.
/// </summary>
public class CollectionDates
{
    public DateTimeOffset OpenDate { get; init; }

    public DateTimeOffset DueDate { get; init; }

    public DateTimeOffset CloseDate { get; init; }
}
