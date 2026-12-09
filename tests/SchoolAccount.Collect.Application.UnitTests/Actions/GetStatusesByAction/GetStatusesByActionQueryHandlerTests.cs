using NSubstitute;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetStatusesByAction;

public class GetStatusesByActionQueryHandlerTests
{
    private const string _actionId = "test-action-id";

    private readonly ICensusReturnStatusReader _mockReturnStatusReader =
        Substitute.For<ICensusReturnStatusReader>();

    private readonly GetStatusesByActionQueryHandler _handler;

    public GetStatusesByActionQueryHandlerTests()
    {
        _handler = new GetStatusesByActionQueryHandler(_mockReturnStatusReader);
    }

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

        // Act
        Result<StatusResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Details[0].Id.ShouldBe("test-id");
        result.Value.Details[0].Name.ShouldBe("test-name");
        result.Value.Details[0].CategoryId.ShouldBe("test-category-id");
        result.Value.Details[0].Ukprn.ShouldBe("test-ukprn");
        result.Value.Details[0].Interesting.ShouldBeFalse();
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

        // Act
        await _handler.Handle(query, TestContext.Current.CancellationToken);

        // Assert
        await _mockReturnStatusReader
            .Received(1)
            .GetCensusReturnStatuses(
                Arg.Is<List<string>>(laestabs => laestabs.Count == 1 && laestabs[0] == "1234567"),
                _actionId,
                Arg.Any<CancellationToken>()
            );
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
