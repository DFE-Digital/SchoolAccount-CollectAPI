using System.Diagnostics.CodeAnalysis;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByActionQueryHandler(
    ICensusReturnStatusReader returnStatusReader,
    ICollectionDatesReader collectionDatesReader
) : IQueryHandler<GetStatusesByActionQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByActionQuery getStatusesByActionQuery,
        CancellationToken cancellationToken
    )
    {
        var actionId = getStatusesByActionQuery.ActionId;

        var collectionDates = await collectionDatesReader.GetCollectionDates(
            actionId,
            cancellationToken
        );

        if (collectionDates is null)
        {
            return Result.Failure<StatusResponse>(
                Error.NotFound("Actions.NotFound", $"The action '{actionId}' was not found.")
            );
        }

        var laestabs = getStatusesByActionQuery
            .OrgDetails.Select(x => x.Laestab)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        var censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            actionId,
            cancellationToken
        );
        var response = StatusResponseMapper.Map(getStatusesByActionQuery.OrgDetails, censusReturn);
        return Result.Success(response);
    }
}
