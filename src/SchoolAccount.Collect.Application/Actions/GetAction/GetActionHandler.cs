using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.SharedKernel;
using static SchoolAccount.Collect.Application.Actions.GetAction.GetActionMapper;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public class GetActionHandler(
    IActionDatesReader actionDatesReader,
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

        var actionDates = await actionDatesReader.GetActionDates(actionId, cancellationToken);

        if (actionDates is null)
        {
            return Result.Failure<GetActionResponse>(
                Error.NotFound("Actions.NotFound", $"The action '{actionId}' was not found.")
            );
        }

        var guidanceUrl = GetGuidanceUrl(actionId);

        var timeline = ActionTimelineCalculator.Calculate(actionDates, timeProvider.GetUtcNow());

        var interested = IsInterested(query.UserDetails);

        var response = MapToGetActionResponse(actionId, timeline, guidanceUrl, interested);

        return Result.Success(response);
    }

    /// <summary>
    /// The action applies to the user when at least one of their organisations is an
    /// establishment with a LAEstab, the same rule the statuses endpoint uses for "Not applicable".
    /// </summary>
    private static bool IsInterested(UserDetails userDetails)
    {
        return userDetails.OrgDetails.Exists(org => !string.IsNullOrEmpty(org.Laestab));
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
