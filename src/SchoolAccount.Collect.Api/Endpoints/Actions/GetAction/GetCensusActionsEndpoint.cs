using SchoolAccount.Collect.Api.Extensions;
using SchoolAccount.Collect.Api.Infrastructure;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;

public class GetActionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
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
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithTags(Tags.Status);
    }
}
