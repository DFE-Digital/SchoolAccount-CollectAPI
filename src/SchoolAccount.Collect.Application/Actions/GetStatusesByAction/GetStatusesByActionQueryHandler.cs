using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByActionQueryHandler(
    ICensusReturnStatusReader returnStatusReader,
    IOptionsSnapshot<ActionsSettings> actionsSettings
) : IQueryHandler<GetStatusesByActionQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByActionQuery getStatusesByActionQuery,
        CancellationToken cancellationToken
    )
    {
        string actionId = getStatusesByActionQuery.Request.ActionId;

        ActionDefinition? action = actionsSettings.Value.Definitions.FirstOrDefault(s =>
            s.Id == actionId
        );

        if (action is null)
        {
            return Result.Failure<StatusResponse>(
                Error.NotFound("Actions.NotFound", $"The action '{actionId}' was not found.")
            );
        }

        var laestabs = getStatusesByActionQuery
            .Request.OrgDetails.Select(x => x.LocalAuthorityCode + x.EstablishmentNumber)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            actionId,
            cancellationToken
        );
        Uri? guidanceUrl = Uri.TryCreate(action.GuidanceUrl, UriKind.Absolute, out Uri? uri)
            ? uri
            : null;
        var responseBuilder = new StatusResponseBuilder(censusReturn, guidanceUrl);
        StatusResponse response = responseBuilder.BuildResponse(
            getStatusesByActionQuery.Request.OrgDetails
        );
        return await Task.FromResult(Result.Success(response));
    }
}
