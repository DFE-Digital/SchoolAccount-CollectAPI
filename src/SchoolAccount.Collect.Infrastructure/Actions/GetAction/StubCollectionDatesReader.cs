using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Infrastructure.Actions.GetAction;

/// <summary>
/// Returns fixed collection dates for any action until the CollectionDates table is ready and
/// CollectionDates:UseDatabase is turned on.
/// The dates are London wall-clock times, matching what the database returns.
/// </summary>
public sealed class StubCollectionDatesReader : ICollectionDatesReader
{
    public Task<CollectionDates?> GetCollectionDates(
        string actionId,
        CancellationToken cancellationToken
    )
    {
        var collectionDates = new CollectionDates
        {
            OpenDate = new DateTime(2026, 10, 1, 9, 0, 0, DateTimeKind.Unspecified),
            DueDate = new DateTime(2026, 10, 28, 17, 0, 0, DateTimeKind.Unspecified),
            CloseDate = new DateTime(2026, 12, 18, 17, 0, 0, DateTimeKind.Unspecified),
        };

        return Task.FromResult<CollectionDates?>(collectionDates);
    }
}
