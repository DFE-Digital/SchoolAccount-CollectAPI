using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;

namespace SchoolAccount.Collect.Infrastructure.Census;

public class CensusReturnStatusReader(
    IOptionsSnapshot<ActionsSettings> actionsSettings,
    IOptionsSnapshot<CensusSettings> censusSettings,
    ILogger<CensusReturnStatusReader> logger
) : ICensusReturnStatusReader
{
    private readonly ActionsSettings _actionsSettings = actionsSettings.Value;
    private readonly CensusSettings _censusSettings = censusSettings.Value;

    public async Task<int?> GetReturnStatusCode(string laestab, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_censusSettings.ConnectionString);
        string sql =
            "SELECT ReturnStatusCode FROM CollectStateLedger.dbo.CollectReturnStatus WHERE LAEStab = @laestab AND Collection = @collection ORDER BY UpdatedAt DESC";

        logger.ExecutingReturnStatusQuery(_censusSettings.CurrentOpenCensus, sql);

        int? returnStatusCode = await connection.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                sql,
                new { LAEStab = laestab, Collection = _censusSettings.CurrentOpenCensus },
                cancellationToken: cancellationToken
            )
        );

        logger.CompletedReturnStatusQuery(returnStatusCode);

        return returnStatusCode;
    }

    public async Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        CancellationToken cancellationToken
    )
    {
        var censusReturn = new CensusReturn
        {
            CollectionName = _censusSettings.CurrentOpenCensusDisplayName,
            CollectionId = _censusSettings.CurrentOpenCensus,
        };

        if (laestabs.Count == 0)
        {
            return censusReturn;
        }

        await using var connection = new SqlConnection(_censusSettings.ConnectionString);
        string sql =
            @"
            SELECT ReturnStatusCode, Errors, Queries, UpdatedAt, LAEStab
            FROM (
                SELECT ReturnStatusCode, Errors, Queries, UpdatedAt, LAEStab,ROW_NUMBER() OVER 
                (PARTITION BY LAEStab, Collection ORDER BY UpdatedAt DESC) AS rn
                FROM CollectStateLedger.dbo.CollectReturnStatus
                WHERE 
                    LAEStab IN @laestabs
                    AND Collection = @collection
                ) ranked
            WHERE rn = 1;";

        var queryParams = new
        {
            Laestabs = laestabs,
            Collection = _censusSettings.CurrentOpenCensus,
        };

        logger.ExecutingCensusReturnStatusQuery(
            laestabs.Count,
            _censusSettings.CurrentOpenCensus,
            sql
        );

        IEnumerable<StatusRow> result = await connection.QueryAsync<StatusRow>(sql, queryParams);
        censusReturn.StatusRows = result.ToList();

        logger.CompletedCensusReturnStatusQuery(censusReturn.StatusRows.Count);

        return censusReturn;
    }

    public async Task<CensusReturn> GetCensusReturnStatuses(
        List<string> laestabs,
        string actionId,
        CancellationToken cancellationToken
    )
    {
        ActionDefinition action = _actionsSettings.Definitions.First(a => a.Id == actionId);

        var censusReturn = new CensusReturn
        {
            CollectionName = action.DisplayName,
            CollectionId = action.Id,
        };

        if (laestabs.Count == 0)
        {
            return censusReturn;
        }

        await using var connection = new SqlConnection(_censusSettings.ConnectionString);
        string sql =
            @"
                SELECT ReturnStatusCode, Errors, Queries, UpdatedAt, LAEStab
                FROM (
                    SELECT ReturnStatusCode, Errors, Queries, UpdatedAt, LAEStab,ROW_NUMBER() OVER 
                    (PARTITION BY LAEStab, Collection ORDER BY UpdatedAt DESC) AS rn
                    FROM CollectStateLedger.dbo.CollectReturnStatus
                    WHERE 
                        LAEStab IN @laestabs
                        AND Collection = @collection
                    ) ranked
                WHERE rn = 1;";

        // An action ID is the value of the Collection column in CollectReturnStatus.

        var queryParams = new { Laestabs = laestabs, Collection = actionId };

        logger.ExecutingCensusReturnStatusQuery(laestabs.Count, action.Id, sql);

        IEnumerable<StatusRow> result = await connection.QueryAsync<StatusRow>(sql, queryParams);
        censusReturn.StatusRows = result.ToList();

        logger.CompletedCensusReturnStatusQuery(censusReturn.StatusRows.Count);

        return censusReturn;
    }
}
