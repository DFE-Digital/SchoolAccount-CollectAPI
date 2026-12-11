using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Configuration;

namespace SchoolAccount.Collect.Infrastructure.Actions;

public class CollectionDatesReader(IOptionsSnapshot<CensusSettings> settings)
    : ICollectionDatesReader
{
    private readonly CensusSettings _settings = settings.Value;

    public async Task<CollectionDates?> GetCollectionDates(
        string actionId,
        CancellationToken cancellationToken
    )
    {
        await using var connection = new SqlConnection(_settings.ConnectionString);
        var sql =
            "SELECT OpenDate, DueDate, CloseDate FROM CollectStateLedger.dbo.CollectionDates WHERE Collection = @actionId";

        return await connection.QuerySingleOrDefaultAsync<CollectionDates>(
            new CommandDefinition(sql, new { actionId }, cancellationToken: cancellationToken)
        );
    }
}
