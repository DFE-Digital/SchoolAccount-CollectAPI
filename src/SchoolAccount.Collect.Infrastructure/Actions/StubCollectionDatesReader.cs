using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Infrastructure.Actions;

/// <summary>
/// Returns fixed collection dates for any action until the CollectionDates table is ready and
/// CollectionDates:UseDatabase is turned on.
/// The dates carry their Europe/London offset (BST until 25 October, GMT after), matching
/// what the database returns.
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
            OpenDate = new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.FromHours(1)),
            DueDate = new DateTimeOffset(2026, 10, 28, 17, 0, 0, TimeSpan.Zero),
            CloseDate = new DateTimeOffset(2026, 12, 18, 17, 0, 0, TimeSpan.Zero),
        };

        return Task.FromResult<CollectionDates?>(collectionDates);
    }
}
