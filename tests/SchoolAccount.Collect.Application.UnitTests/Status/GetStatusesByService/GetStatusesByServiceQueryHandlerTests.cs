using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByService;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Status.GetStatusesByService;

public class GetStatusesByServiceQueryHandlerTests
{
    private const string _serviceId = "test-service-id";

    private readonly ICensusReturnStatusReader _mockReturnStatusReader =
        Substitute.For<ICensusReturnStatusReader>();

    [Fact]
    public async Task Correct_organisations_are_returned_from_valid_input()
    {
        // Arrange
        GetStatusesByServiceQuery query = CreateQuery(_serviceId);

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _serviceId,
                Arg.Any<CancellationToken>()
            )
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
        GetStatusesByServiceQueryHandler handler = CreateHandler(new Service { Id = _serviceId });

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

    [Theory]
    [InlineData(
        "https://example.test/guidance/test.json",
        "https://example.test/guidance/test.json"
    )]
    [InlineData("", null)]
    [InlineData("not-a-url", null)]
    [InlineData(null, null)]
    public async Task Actions_include_the_guidance_url_of_the_requested_service(
        string? configuredGuidance,
        string? expectedGuidance
    )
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
                    CategoryId = "001",
                    Ukprn = "test-ukprn",
                    LocalAuthorityCode = "123",
                    EstablishmentNumber = "4567",
                },
            },
            ServiceId = _serviceId,
        };

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _serviceId,
                Arg.Any<CancellationToken>()
            )
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-collection-name",
                        CollectionId = _serviceId,
                    }
                )
            );
        GetStatusesByServiceQueryHandler handler = CreateHandler(
            new Service
            {
                Id = "other-service-id",
                GuidanceUrl = "https://example.test/other.json",
            },
            new Service { Id = _serviceId, GuidanceUrl = configuredGuidance! }
        );

        // Act
        Result<StatusResponse> result = await handler.Handle(
            new GetStatusesByServiceQuery(requestModel),
            CancellationToken.None
        );

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Details[0].Actions.Count.ShouldBe(1);
        result.Value.Details[0].Actions[0].GuidanceUrl?.ToString().ShouldBe(expectedGuidance);
    }

    [Fact]
    public async Task Unknown_service_returns_not_found_without_querying_the_database()
    {
        // Arrange
        GetStatusesByServiceQuery query = CreateQuery("unknown-service-id");
        GetStatusesByServiceQueryHandler handler = CreateHandler(new Service { Id = _serviceId });

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
        result.Error.Code.ShouldBe("Services.NotFound");
        await _mockReturnStatusReader
            .DidNotReceive()
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Missing_services_configuration_returns_not_found()
    {
        // Arrange
        GetStatusesByServiceQuery query = CreateQuery(_serviceId);
        IOptionsSnapshot<ServicesSettings> settings = Substitute.For<
            IOptionsSnapshot<ServicesSettings>
        >();
        settings.Value.Returns(new ServicesSettings());
        var handler = new GetStatusesByServiceQueryHandler(_mockReturnStatusReader, settings);

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    private GetStatusesByServiceQueryHandler CreateHandler(params Service[] services)
    {
        IOptionsSnapshot<ServicesSettings> settings = Substitute.For<
            IOptionsSnapshot<ServicesSettings>
        >();
        settings.Value.Returns(new ServicesSettings { Services = services });

        return new GetStatusesByServiceQueryHandler(_mockReturnStatusReader, settings);
    }

    private static GetStatusesByServiceQuery CreateQuery(string serviceId)
    {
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
            ServiceId = serviceId,
        };

        return new GetStatusesByServiceQuery(requestModel);
    }
}
