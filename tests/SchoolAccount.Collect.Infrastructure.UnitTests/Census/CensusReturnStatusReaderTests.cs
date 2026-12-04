using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Census.GetCensusActions;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Infrastructure.Census;
using Shouldly;

namespace SchoolAccount.Collect.Infrastructure.UnitTests.Census;

public class CensusReturnStatusReaderTests
{
    private static readonly CensusSettings _censusSettings = new()
    {
        ConnectionString = "Server=db.invalid;Database=CollectStateLedger;Connect Timeout=1",
        CurrentOpenCensus = "SchoolCensus2026_Autumn",
        CurrentOpenCensusDisplayName = "Autumn School Census",
    };

    [Fact]
    public async Task Census_statuses_without_laestabs_return_the_current_open_census()
    {
        // Arrange
        CensusReturnStatusReader reader = CreateReader();

        // Act
        CensusReturn result = await reader.GetCensusReturnStatuses(
            [],
            TestContext.Current.CancellationToken
        );

        // Assert
        result.CollectionId.ShouldBe("SchoolCensus2026_Autumn");
        result.CollectionName.ShouldBe("Autumn School Census");
        result.StatusRows.ShouldBeEmpty();
    }

    [Fact]
    public async Task Action_statuses_without_laestabs_return_the_requested_action()
    {
        // Arrange
        CensusReturnStatusReader reader = CreateReader(
            new ActionDefinition
            {
                Id = "SchoolCensus2026_Autumn",
                DisplayName = "Autumn School Census",
            },
            new ActionDefinition
            {
                Id = "SchoolCensus2027_Spring",
                DisplayName = "Spring School Census",
            }
        );

        // Act
        CensusReturn result = await reader.GetCensusReturnStatuses(
            [],
            "SchoolCensus2027_Spring",
            TestContext.Current.CancellationToken
        );

        // Assert
        result.CollectionId.ShouldBe("SchoolCensus2027_Spring");
        result.CollectionName.ShouldBe("Spring School Census");
        result.StatusRows.ShouldBeEmpty();
    }

    [Fact]
    public async Task Action_statuses_for_an_unknown_action_throw()
    {
        // Arrange
        CensusReturnStatusReader reader = CreateReader(
            new ActionDefinition
            {
                Id = "SchoolCensus2026_Autumn",
                DisplayName = "Autumn School Census",
            }
        );

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(() =>
            reader.GetCensusReturnStatuses(
                ["1234567"],
                "unknown-action-id",
                TestContext.Current.CancellationToken
            )
        );
    }

    private static CensusReturnStatusReader CreateReader(params ActionDefinition[] actions)
    {
        IOptionsSnapshot<ActionsSettings> actionsSettings = Substitute.For<
            IOptionsSnapshot<ActionsSettings>
        >();
        actionsSettings.Value.Returns(new ActionsSettings { Definitions = actions });

        IOptionsSnapshot<CensusSettings> censusSettings = Substitute.For<
            IOptionsSnapshot<CensusSettings>
        >();
        censusSettings.Value.Returns(_censusSettings);

        return new CensusReturnStatusReader(
            actionsSettings,
            censusSettings,
            NullLogger<CensusReturnStatusReader>.Instance
        );
    }
}
