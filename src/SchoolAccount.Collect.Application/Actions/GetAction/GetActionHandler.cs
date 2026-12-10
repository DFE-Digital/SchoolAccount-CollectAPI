using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;
using static SchoolAccount.Collect.Application.Actions.GetAction.GetActionMapper;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public class GetActionHandler(
    ICollectionDatesReader collectionDatesReader,
    IOptionsSnapshot<GuidanceSettings> guidanceSettings
) : IQueryHandler<GetActionQuery, GetActionResponse>
{
    public async Task<Result<GetActionResponse>> Handle(
        GetActionQuery query,
        CancellationToken cancellationToken
    )
    {
        string actionId = query.ActionId;

        CollectionDates? collectionDates = await collectionDatesReader.GetCollectionDates(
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

        Uri? guidanceUrl = GetGuidanceUrl(actionId);

        GetActionResponse response = MapToGetActionResponse(actionId, collectionDates, guidanceUrl);

        return Result.Success(response);
    }

    private Uri? GetGuidanceUrl(string actionId)
    {
        string? baseUrl = guidanceSettings.Value.BaseUrl;

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? baseUri))
        {
            return null;
        }

        string directory = baseUri.AbsoluteUri.EndsWith('/')
            ? baseUri.AbsoluteUri
            : $"{baseUri.AbsoluteUri}/";

        return new Uri(new Uri(directory), $"{Uri.EscapeDataString(actionId)}.json");
    }
}
