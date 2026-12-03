using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByService;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByServiceQueryHandler(
    ICensusReturnStatusReader returnStatusReader,
    IOptionsSnapshot<ServicesSettings> servicesSettings
) : IQueryHandler<GetStatusesByServiceQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByServiceQuery getStatusesByServiceQuery,
        CancellationToken cancellationToken
    )
    {
        string serviceId = getStatusesByServiceQuery.Request.ServiceId;

        bool serviceExists =
            servicesSettings.Value.Services?.Any(service => service.Id == serviceId) is true;

        if (!serviceExists)
        {
            return Result.Failure<StatusResponse>(
                Error.NotFound("Services.NotFound", $"The service '{serviceId}' was not found.")
            );
        }

        var laestabs = getStatusesByServiceQuery
            .Request.OrgDetails.Select(x => x.LocalAuthorityCode + x.EstablishmentNumber)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            serviceId,
            cancellationToken
        );
        var responseBuilder = new StatusResponseBuilder(censusReturn);
        StatusResponse response = responseBuilder.BuildResponse(
            getStatusesByServiceQuery.Request.OrgDetails
        );
        return await Task.FromResult(Result.Success(response));
    }
}
