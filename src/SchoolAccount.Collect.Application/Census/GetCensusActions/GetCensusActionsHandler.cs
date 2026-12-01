using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.SharedKernel;

namespace SchoolAccount.Collect.Application.Census.GetCensusActions;

public class GetCensusActionsHandler(
    ICensusReturnStatusReader returnStatusReader,
    IOptionsSnapshot<ServicesSettings> settings
) : IQueryHandler<GetCensusActionsQuery, CensusActionsResponse>
{
    private readonly ServicesSettings _settings = settings.Value;

    public async Task<Result<CensusActionsResponse>> Handle(
        GetCensusActionsQuery query,
        CancellationToken cancellationToken
    )
    {
        OrgDetails firstOrganisation =
            query.Request.UserDetails.OrgDetails.FirstOrDefault()
            ?? throw new ArgumentException("No organisation has been provided.");

        int? status = await returnStatusReader.GetReturnStatusCode(
            firstOrganisation.Laestab,
            query.Request.CensusId,
            cancellationToken
        );
        string guidanceUrl = _settings
            .Services.First(s => s.Id == query.Request.CensusId)
            .GuidanceUrl;

        CensusActionsResponse response = StubbedCensusResponse.Create(guidanceUrl, status);

        return await Task.FromResult(Result.Success(response));
    }
}
