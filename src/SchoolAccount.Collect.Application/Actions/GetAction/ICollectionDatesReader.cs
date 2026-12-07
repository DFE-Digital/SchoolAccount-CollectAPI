namespace SchoolAccount.Collect.Application.Actions.GetAction;

public interface ICollectionDatesReader
{
    Task<CollectionDates?> GetCollectionDates(string actionId, CancellationToken cancellationToken);
}
