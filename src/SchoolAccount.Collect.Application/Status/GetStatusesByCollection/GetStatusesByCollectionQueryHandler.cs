using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByCollection;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
public sealed class GetStatusesByCollectionQueryHandler(
    ICensusReturnStatusReader returnStatusReader,
    IOptionsSnapshot<CollectionsSettings> collectionsSettings
) : IQueryHandler<GetStatusesByCollectionQuery, StatusResponse>
{
    public async Task<Result<StatusResponse>> Handle(
        GetStatusesByCollectionQuery getStatusesByCollectionQuery,
        CancellationToken cancellationToken
    )
    {
        string collectionId = getStatusesByCollectionQuery.Request.CollectionId;

        Collection? collection = collectionsSettings.Value.Collections?.FirstOrDefault(s =>
            s.Id == collectionId
        );

        if (collection is null)
        {
            return Result.Failure<StatusResponse>(
                Error.NotFound(
                    "Collections.NotFound",
                    $"The collection '{collectionId}' was not found."
                )
            );
        }

        var laestabs = getStatusesByCollectionQuery
            .Request.OrgDetails.Select(x => x.LocalAuthorityCode + x.EstablishmentNumber)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

        CensusReturn censusReturn = await returnStatusReader.GetCensusReturnStatuses(
            laestabs,
            collectionId,
            cancellationToken
        );
        Uri? guidanceUrl = Uri.TryCreate(collection.GuidanceUrl, UriKind.Absolute, out Uri? uri)
            ? uri
            : null;
        var responseBuilder = new StatusResponseBuilder(censusReturn, guidanceUrl);
        StatusResponse response = responseBuilder.BuildResponse(
            getStatusesByCollectionQuery.Request.OrgDetails
        );
        return await Task.FromResult(Result.Success(response));
    }
}
