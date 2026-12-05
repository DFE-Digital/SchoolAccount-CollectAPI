using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetStatusesByAction;

public class GetStatusesByActionQueryHandlerTests
{
    private const string _actionId = "test-action-id";

    private readonly ICensusReturnStatusReader _mockReturnStatusReader =
        Substitute.For<ICensusReturnStatusReader>();

    [Fact]
    public async Task Correct_organisations_are_returned_from_valid_input()
    {
        // Arrange
        GetStatusesByActionQuery query = CreateQuery(_actionId);

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _actionId,
                Arg.Any<CancellationToken>()
            )
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-action-name",
                        CollectionId = "test-action-id",
                        StatusRows = new List<StatusRow>
                        {
                            new() { LAEStab = "1234567", ReturnStatusCode = 7 },
                        },
                    }
                )
            );
        GetStatusesByActionQueryHandler handler = CreateHandler(
            new ActionDefinition { Id = _actionId }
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
    public async Task Actions_include_the_guidance_url_of_the_requested_action(
        string? configuredGuidance,
        string? expectedGuidance
    )
    {
        // Arrange
        GetStatusesByActionQuery query = new(
            _actionId,
            new List<OrgDetails>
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
            }
        );

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _actionId,
                Arg.Any<CancellationToken>()
            )
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-action-name",
                        CollectionId = _actionId,
                    }
                )
            );
        GetStatusesByActionQueryHandler handler = CreateHandler(
            new ActionDefinition
            {
                Id = "other-action-id",
                GuidanceUrl = "https://example.test/other.json",
            },
            new ActionDefinition { Id = _actionId, GuidanceUrl = configuredGuidance! }
        );

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Details[0].Actions.Count.ShouldBe(1);
        result.Value.Details[0].Actions[0].GuidanceUrl?.ToString().ShouldBe(expectedGuidance);
    }

    [Fact]
    public async Task Unknown_action_returns_not_found_without_querying_the_database()
    {
        // Arrange
        GetStatusesByActionQuery query = CreateQuery("unknown-action-id");
        GetStatusesByActionQueryHandler handler = CreateHandler(
            new ActionDefinition { Id = _actionId }
        );

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
        result.Error.Code.ShouldBe("Actions.NotFound");
        await _mockReturnStatusReader
            .DidNotReceive()
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Missing_actions_configuration_returns_not_found()
    {
        // Arrange
        GetStatusesByActionQuery query = CreateQuery(_actionId);
        IOptionsSnapshot<ActionsSettings> settings = Substitute.For<
            IOptionsSnapshot<ActionsSettings>
        >();
        settings.Value.Returns(new ActionsSettings());
        var handler = new GetStatusesByActionQueryHandler(_mockReturnStatusReader, settings);

        // Act
        Result<StatusResponse> result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    [Fact]
    public async Task Only_complete_laestabs_are_sent_to_the_reader()
    {
        // Arrange
        GetStatusesByActionQuery query = new(
            _actionId,
            new List<OrgDetails>
            {
                CreateOrganisation("complete-school", "123", "4567"),
                CreateOrganisation("la-code-only", "123", null),
                CreateOrganisation("establishment-number-only", null, "4567"),
                CreateOrganisation("trust", null, null),
            }
        );

        _mockReturnStatusReader
            .GetCensusReturnStatuses(
                Arg.Any<List<string>>(),
                _actionId,
                Arg.Any<CancellationToken>()
            )
            .Returns(
                Task.FromResult(
                    new CensusReturn
                    {
                        CollectionName = "test-action-name",
                        CollectionId = _actionId,
                    }
                )
            );
        GetStatusesByActionQueryHandler handler = CreateHandler(
            new ActionDefinition { Id = _actionId }
        );

        // Act
        await handler.Handle(query, TestContext.Current.CancellationToken);

        // Assert
        await _mockReturnStatusReader
            .Received(1)
            .GetCensusReturnStatuses(
                Arg.Is<List<string>>(laestabs => laestabs.Count == 1 && laestabs[0] == "1234567"),
                _actionId,
                Arg.Any<CancellationToken>()
            );
    }

    private GetStatusesByActionQueryHandler CreateHandler(params ActionDefinition[] actions)
    {
        IOptionsSnapshot<ActionsSettings> settings = Substitute.For<
            IOptionsSnapshot<ActionsSettings>
        >();
        settings.Value.Returns(new ActionsSettings { Definitions = actions });

        return new GetStatusesByActionQueryHandler(_mockReturnStatusReader, settings);
    }

    private static GetStatusesByActionQuery CreateQuery(string actionId)
    {
        return new GetStatusesByActionQuery(
            actionId,
            new List<OrgDetails>
            {
                new()
                {
                    Id = "test-id",
                    Name = "test-name",
                    CategoryId = "test-category-id",
                    Ukprn = "test-ukprn",
                },
            }
        );
    }

    private static OrgDetails CreateOrganisation(
        string id,
        string? localAuthorityCode,
        string? establishmentNumber
    )
    {
        return new OrgDetails
        {
            Id = id,
            Name = $"{id} name",
            CategoryId = "001",
            Ukprn = $"{id}-ukprn",
            LocalAuthorityCode = localAuthorityCode,
            EstablishmentNumber = establishmentNumber,
        };
    }
}
