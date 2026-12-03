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
    public async Task Collection_statuses_without_laestabs_return_the_requested_collection()
    {
        // Arrange
        CensusReturnStatusReader reader = CreateReader(
            new Collection { Id = "SchoolCensus2026_Autumn", DisplayName = "Autumn School Census" },
            new Collection { Id = "SchoolCensus2027_Spring", DisplayName = "Spring School Census" }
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
    public async Task Collection_statuses_for_an_unknown_collection_throw()
    {
        // Arrange
        CensusReturnStatusReader reader = CreateReader(
            new Collection { Id = "SchoolCensus2026_Autumn", DisplayName = "Autumn School Census" }
        );

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(() =>
            reader.GetCensusReturnStatuses(
                ["1234567"],
                "unknown-collection-id",
                TestContext.Current.CancellationToken
            )
        );
    }

    private static CensusReturnStatusReader CreateReader(params Collection[] collections)
    {
        IOptionsSnapshot<CollectionsSettings> collectionsSettings = Substitute.For<
            IOptionsSnapshot<CollectionsSettings>
        >();
        collectionsSettings.Value.Returns(new CollectionsSettings { Collections = collections });

        IOptionsSnapshot<CensusSettings> censusSettings = Substitute.For<
            IOptionsSnapshot<CensusSettings>
        >();
        censusSettings.Value.Returns(_censusSettings);

        return new CensusReturnStatusReader(
            collectionsSettings,
            censusSettings,
            NullLogger<CensusReturnStatusReader>.Instance
        );
    }
}
