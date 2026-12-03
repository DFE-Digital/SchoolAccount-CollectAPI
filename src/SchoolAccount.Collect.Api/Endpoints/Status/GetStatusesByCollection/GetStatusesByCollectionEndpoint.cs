using System.Diagnostics.CodeAnalysis;
using SchoolAccount.Collect.Api.Extensions;
using SchoolAccount.Collect.Api.Infrastructure;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Status.GetStatusesByCollection;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByCollection;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.AllConstructors)]
internal sealed class GetStatusesByCollectionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
                "status/{collectionId}",
                async (
                    [AsParameters] GetStatusesByCollectionRequest request,
                    IQueryHandler<GetStatusesByCollectionQuery, StatusResponse> handler,
                    CancellationToken cancellationToken
                ) =>
                {
                    GetStatusesByCollectionQuery query = request.ToQuery();

                    Result<StatusResponse> result = await handler.Handle(query, cancellationToken);

                    return result.Match(Results.Ok, CustomResults.Problem);
                }
            )
            .WithName("GetStatusesByCollection")
            .WithSummary("Get status of the collection")
            .WithDescription("Retrieves the status of the collection")
            .Produces<StatusResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithTags(Tags.Status);
    }
}
