namespace SchoolAccount.Collect.Application.Census.GetCensusActions;

public interface ICensusReturnStatusReader
{
    Task<int?> GetReturnStatusCode(
        string laestab,
        string serviceId,
        CancellationToken cancellationToken
    );

    Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        string serviceId,
        CancellationToken cancellationToken
    );
}
