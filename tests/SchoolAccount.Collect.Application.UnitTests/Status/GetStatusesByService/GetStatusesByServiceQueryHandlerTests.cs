using NSubstitute;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByService;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Status.GetStatusesByService;

public class GetStatusesByServiceQueryHandlerTests
{
    [Fact]
    public async Task Handler_takes_a_getstatusrequestmodel_and_returns_a_statusresponse()
    {
        // Arrange
        var requestModel = new GetStatusesByServiceRequestModel
        {
            OrgDetails = new List<OrgDetails>
            {
                new()
                {
                    Id = "test-id",
                    Name = "test-name",
                    CategoryId = "test-category-id",
                    Ukprn = "test-ukprn",
                },
            },
            ServiceId = "test-service-id",
        };

        var query = new GetStatusesByServiceQuery(requestModel);

        ICensusReturnStatusReader mockReturnStatusReader =
            Substitute.For<ICensusReturnStatusReader>();
        mockReturnStatusReader
            .GetCensusReturnStatuses(Arg.Any<List<string>>(), Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-collection-name",
                        CollectionId = "test-collection-id",
                        StatusRows = new List<StatusRow>
                        {
                            new() { LAEStab = "1234567", ReturnStatusCode = 7 },
                        },
                    }
                )
            );
        var handler = new GetStatusesByServiceQueryHandler(mockReturnStatusReader);

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Details[0].Id.ShouldBe("test-id");
        result.Value.Details[0].Name.ShouldBe("test-name");
        result.Value.Details[0].CategoryId.ShouldBe("test-category-id");
        result.Value.Details[0].Ukprn.ShouldBe("test-ukprn");
        result.Value.Details[0].Interesting.ShouldBeFalse();
    }
}
