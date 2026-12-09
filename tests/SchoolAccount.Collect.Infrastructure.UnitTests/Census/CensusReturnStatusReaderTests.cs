using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Abstractions.Data;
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
        CensusReturnStatusReader reader = CreateReader();

        // Act
        CensusReturn result = await reader.GetCensusReturnStatuses(
            [],
            "SchoolCensus2027_Spring",
            TestContext.Current.CancellationToken
        );

        // Assert
        result.CollectionId.ShouldBe("SchoolCensus2027_Spring");
        result.CollectionName.ShouldBeNull();
        result.StatusRows.ShouldBeEmpty();
    }

    private static CensusReturnStatusReader CreateReader()
    {
        IOptionsSnapshot<CensusSettings> censusSettings = Substitute.For<
            IOptionsSnapshot<CensusSettings>
        >();
        censusSettings.Value.Returns(_censusSettings);

        return new CensusReturnStatusReader(
            censusSettings,
            NullLogger<CensusReturnStatusReader>.Instance
        );
    }
}
