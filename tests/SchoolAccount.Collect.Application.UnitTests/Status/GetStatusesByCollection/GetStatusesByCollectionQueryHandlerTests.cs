using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.Application.Status.GetStatusesByCollection;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Status.GetStatusesByCollection;

public class GetStatusesByCollectionQueryHandlerTests
{
    private const string _collectionId = "test-collection-id";

    private readonly ICensusReturnStatusReader _mockReturnStatusReader =
        Substitute.For<ICensusReturnStatusReader>();

    [Fact]
    public async Task Correct_organisations_are_returned_from_valid_input()
    {
        // Arrange
        GetStatusesByCollectionQuery query = CreateQuery(_collectionId);

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _collectionId,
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
        GetStatusesByCollectionQueryHandler handler = CreateHandler(
            new Collection { Id = _collectionId }
        );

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
    public async Task Actions_include_the_guidance_url_of_the_requested_collection(
        string? configuredGuidance,
        string? expectedGuidance
    )
    {
        // Arrange
        var requestModel = new GetStatusesByCollectionRequestModel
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
            CollectionId = _collectionId,
        };

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _collectionId,
                Arg.Any<CancellationToken>()
            )
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-collection-name",
                        CollectionId = _collectionId,
                    }
                )
            );
        GetStatusesByCollectionQueryHandler handler = CreateHandler(
            new Collection
            {
                Id = "other-collection-id",
                GuidanceUrl = "https://example.test/other.json",
            },
            new Collection { Id = _collectionId, GuidanceUrl = configuredGuidance! }
        );

        // Act
        Result<StatusResponse> result = await handler.Handle(
            new GetStatusesByCollectionQuery(requestModel),
            CancellationToken.None
        );

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Details[0].Actions.Count.ShouldBe(1);
        result.Value.Details[0].Actions[0].GuidanceUrl?.ToString().ShouldBe(expectedGuidance);
    }

    [Fact]
    public async Task Unknown_collection_returns_not_found_without_querying_the_database()
    {
        // Arrange
        GetStatusesByCollectionQuery query = CreateQuery("unknown-collection-id");
        GetStatusesByCollectionQueryHandler handler = CreateHandler(
            new Collection { Id = _collectionId }
        );

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
        result.Error.Code.ShouldBe("Collections.NotFound");
        await _mockReturnStatusReader
            .DidNotReceive()
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Missing_collections_configuration_returns_not_found()
    {
        // Arrange
        GetStatusesByCollectionQuery query = CreateQuery(_collectionId);
        IOptionsSnapshot<CollectionsSettings> settings = Substitute.For<
            IOptionsSnapshot<CollectionsSettings>
        >();
        settings.Value.Returns(new CollectionsSettings());
        var handler = new GetStatusesByCollectionQueryHandler(_mockReturnStatusReader, settings);

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    private GetStatusesByCollectionQueryHandler CreateHandler(params Collection[] collections)
    {
        IOptionsSnapshot<CollectionsSettings> settings = Substitute.For<
            IOptionsSnapshot<CollectionsSettings>
        >();
        settings.Value.Returns(new CollectionsSettings { Collections = collections });

        return new GetStatusesByCollectionQueryHandler(_mockReturnStatusReader, settings);
    }

    private static GetStatusesByCollectionQuery CreateQuery(string collectionId)
    {
        var requestModel = new GetStatusesByCollectionRequestModel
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
            CollectionId = collectionId,
        };

        return new GetStatusesByCollectionQuery(requestModel);
    }
}
