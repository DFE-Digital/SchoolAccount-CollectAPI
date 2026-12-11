using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;
using static SchoolAccount.Collect.Application.Actions.GetAction.GetActionMapper;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public class GetActionHandler(
    ICollectionDatesReader collectionDatesReader,
    IOptionsSnapshot<GuidanceSettings> guidanceSettings,
    TimeProvider timeProvider
) : IQueryHandler<GetActionQuery, GetActionResponse>
{
    public async Task<Result<GetActionResponse>> Handle(
        GetActionQuery query,
        CancellationToken cancellationToken
    )
    {
        var actionId = query.ActionId;

        var collectionDates = await collectionDatesReader.GetCollectionDates(
            actionId,
            cancellationToken
        );

        if (collectionDates is null)
        {
            return Result.Failure<GetActionResponse>(
                Error.NotFound(
                    "GetAction",
                    $"No collection dates were found for action: {actionId}"
                )
            );
        }

        var guidanceUrl = GetGuidanceUrl(actionId);

        var utcNow = timeProvider.GetUtcNow();
        var response = MapToGetActionResponse(actionId, collectionDates, guidanceUrl, utcNow);

        return Result.Success(response);
    }

    private Uri? GetGuidanceUrl(string actionId)
    {
        var baseUrl = guidanceSettings.Value.BaseUrl;

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
        {
            return null;
        }

        var directory = baseUri.AbsoluteUri.EndsWith('/')
            ? baseUri.AbsoluteUri
            : $"{baseUri.AbsoluteUri}/";

        return new Uri(new Uri(directory), $"{Uri.EscapeDataString(actionId)}.json");
    }
}
