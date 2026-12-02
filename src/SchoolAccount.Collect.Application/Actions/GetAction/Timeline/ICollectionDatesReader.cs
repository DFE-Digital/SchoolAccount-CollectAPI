namespace SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

public interface ICollectionDatesReader
{
    Task<CollectionDates?> GetCollectionDates(string actionId, CancellationToken cancellationToken);
}
