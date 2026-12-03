namespace SchoolAccount.Collect.Application.Census.GetCensusActions;

public interface ICensusReturnStatusReader
{
    Task<int?> GetReturnStatusCode(string laestab, CancellationToken cancellationToken);

    Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        CancellationToken cancellationToken
    );

    Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        string collectionId,
        CancellationToken cancellationToken
    );
}
