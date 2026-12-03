using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction.Timeline;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public class GetActionHandler(
    ICollectionDatesReader collectionDatesReader,
    TimelineResponseBuilder timelineResponseBuilder
) : IQueryHandler<GetActionQuery, GetActionResponse>
{
    public async Task<Result<GetActionResponse>> Handle(
        GetActionQuery query,
        CancellationToken cancellationToken
    )
    {
        string actionId = query.Request.ActionId;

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

        var response = new GetActionResponse
        {
            ActionName = actionId,
            Timeline = timelineResponseBuilder.BuildResponse(collectionDates),
        };

        return Result.Success(response);
    }
}
