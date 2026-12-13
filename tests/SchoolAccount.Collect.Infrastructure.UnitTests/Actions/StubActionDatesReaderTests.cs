using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Infrastructure.Actions;
using Shouldly;

namespace SchoolAccount.Collect.Infrastructure.UnitTests.Actions;

public class StubActionDatesReaderTests
{
    private readonly StubActionDatesReader _reader = new();

    [Theory]
    [InlineData("SchoolCensus2026_Autumn")]
    [InlineData("any-other-action")]
    public async Task Returns_dates_for_any_action(string actionId)
    {
        // Act
        var actionDates = await _reader.GetActionDates(
            actionId,
            TestContext.Current.CancellationToken
        );

        // Assert
        actionDates.ShouldNotBeNull();
    }

    [Fact]
    public async Task Returns_dates_in_timeline_order()
    {
        // Act
        var actionDates = await _reader.GetActionDates(
            "SchoolCensus2026_Autumn",
            TestContext.Current.CancellationToken
        );

        // Assert
        actionDates.ShouldNotBeNull();
        actionDates.OpenDate.ShouldBeLessThan(actionDates.DueDate);
        actionDates.DueDate.ShouldBeLessThan(actionDates.CloseDate);
    }

    [Fact]
    public async Task Returns_dates_with_their_london_offset()
    {
        // Act
        var actionDates = await _reader.GetActionDates(
            "SchoolCensus2026_Autumn",
            TestContext.Current.CancellationToken
        );

        // Assert
        actionDates.ShouldNotBeNull();
        actionDates.OpenDate.Offset.ShouldBe(TimeSpan.FromHours(1));
        actionDates.DueDate.Offset.ShouldBe(TimeSpan.Zero);
        actionDates.CloseDate.Offset.ShouldBe(TimeSpan.Zero);
    }
}
