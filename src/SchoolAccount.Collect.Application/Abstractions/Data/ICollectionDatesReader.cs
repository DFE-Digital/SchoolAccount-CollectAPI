using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Application.Abstractions.Data;

public interface ICollectionDatesReader
{
    Task<CollectionDates?> GetCollectionDates(string actionId, CancellationToken cancellationToken);
}
