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
) : IQueryHandler<GetStatusesByActionQuery, IReadOnlyList<StatusResponse>>
{
    public async Task<Result<IReadOnlyList<StatusResponse>>> Handle(
        GetStatusesByActionQuery getStatusesByActionQuery,
        CancellationToken cancellationToken
    )
    {
        string actionId = getStatusesByActionQuery.ActionId;

        CollectionDates? collectionDates = await collectionDatesReader.GetCollectionDates(
            actionId,
            cancellationToken
        );

        if (collectionDates is null)
        {
            return Result.Failure<IReadOnlyList<StatusResponse>>(
                Error.NotFound("Actions.NotFound", $"The action '{actionId}' was not found.")
            );
        }

        var laestabs = getStatusesByActionQuery
            .OrgDetails.Select(x => x.Laestab)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            actionId,
            cancellationToken
        );
        IReadOnlyList<StatusResponse> response = StatusResponseMapper.Map(
            getStatusesByActionQuery.OrgDetails,
            censusReturn
        );
        return Result.Success(response);
    }
}
