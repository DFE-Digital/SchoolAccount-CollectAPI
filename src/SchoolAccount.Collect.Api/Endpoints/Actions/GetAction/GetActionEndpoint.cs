using SchoolAccount.Collect.Api.Extensions;
using SchoolAccount.Collect.Api.Infrastructure;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.SharedKernel;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;

public class GetActionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(
                "actions/{actionId}",
                async (
                    [AsParameters] GetActionRequest request,
                    IQueryHandler<GetActionQuery, GetActionResponse> handler,
                    CancellationToken cancellationToken
                ) =>
                {
                    GetActionQuery query = request.ToQuery();

                    Result<GetActionResponse> result = await handler.Handle(
                        query,
                        cancellationToken
                    );

                    return result.Match(Results.Ok, CustomResults.Problem);
                }
            )
            .WithName("GetActionDetails")
            .WithSummary("Get details of a Collect action")
            .WithDescription("Retrieves the details of a Collect action")
            .Produces<GetActionResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(Status404NotFound)
            .WithTags(Tags.Actions);
    }
}
