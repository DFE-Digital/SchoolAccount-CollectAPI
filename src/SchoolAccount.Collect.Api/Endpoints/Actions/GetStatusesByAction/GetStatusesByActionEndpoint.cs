using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using SchoolAccount.Collect.Api.Extensions;
using SchoolAccount.Collect.Api.Infrastructure;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Api.Endpoints.Actions.GetStatusesByAction;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
internal sealed class GetStatusesByActionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
                "actions/{actionId}/statuses",
                async (
                    [FromRoute] string actionId,
                    [FromBody] GetStatusesByActionRequest request,
                    IQueryHandler<GetStatusesByActionQuery, IReadOnlyList<StatusResponse>> handler,
                    CancellationToken cancellationToken
                ) =>
                {
                    GetStatusesByActionQuery query = request.ToQuery(actionId);

                    Result<IReadOnlyList<StatusResponse>> result = await handler.Handle(
                        query,
                        cancellationToken
                    );

                    return result.Match(Results.Ok, CustomResults.Problem);
                }
            )
            .WithName("GetStatusesByAction")
            .WithSummary("Get statuses for an action")
            .WithDescription("Retrieves the status of an action for each organisation")
            .Produces<IReadOnlyList<StatusResponse>>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithTags(Tags.Actions);
    }
}
