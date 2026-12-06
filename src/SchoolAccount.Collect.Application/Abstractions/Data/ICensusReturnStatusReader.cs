namespace SchoolAccount.Collect.Application.Abstractions.Data;

public interface ICensusReturnStatusReader
{
    Task<int?> GetReturnStatusCode(string laestab, CancellationToken cancellationToken);

    Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        CancellationToken cancellationToken
    );

    Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        string actionId,
        CancellationToken cancellationToken
    );
}
