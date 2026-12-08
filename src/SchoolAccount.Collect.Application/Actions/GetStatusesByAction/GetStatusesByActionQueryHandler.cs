using System.Diagnostics.CodeAnalysis;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByActionQueryHandler(ICensusReturnStatusReader returnStatusReader)
    : IQueryHandler<GetStatusesByActionQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByActionQuery getStatusesByActionQuery,
        CancellationToken cancellationToken
    )
    {
        string actionId = getStatusesByActionQuery.ActionId;

        var laestabs = getStatusesByActionQuery
            .OrgDetails.Select(x => x.Laestab)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            actionId,
            cancellationToken
        );
        StatusResponse response = StatusResponseMapper.Map(
            getStatusesByActionQuery.OrgDetails,
            censusReturn
        );
        return Result.Success(response);
    }
}
