using System.Diagnostics.CodeAnalysis;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByService;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByServiceQueryHandler(ICensusReturnStatusReader returnStatusReader)
    : IQueryHandler<GetStatusesByServiceQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByServiceQuery getStatusesByServiceQuery,
        CancellationToken cancellationToken
    )
    {
        var laestabs = getStatusesByServiceQuery
            .Request.OrgDetails.Select(x => x.LocalAuthorityCode + x.EstablishmentNumber)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            getStatusesByServiceQuery.Request.ServiceId,
            cancellationToken
        );
        var responseBuilder = new StatusResponseBuilder(censusReturn);
        StatusResponse response = responseBuilder.BuildResponse(
            getStatusesByServiceQuery.Request.OrgDetails
        );
        return await Task.FromResult(Result.Success(response));
    }
}
