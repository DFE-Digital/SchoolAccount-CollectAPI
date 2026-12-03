using System.Globalization;
using SchoolAccount.Collect.Application.Helpers;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Helpers;

public class LondonTimeTests
{
    [Theory]
    [InlineData("2026-01-15T17:00:00")] // Winter (GMT)
    [InlineData("2026-03-29T00:59:00")] // Just before clocks go forward
    [InlineData("2026-03-29T02:00:00")] // Clocks have gone forward
    [InlineData("2026-07-15T17:00:00")] // Summer (BST)
    [InlineData("2026-07-15T00:00:00")] // Midnight in summer (BST)
    [InlineData("2026-10-25T00:59:00")] // Just before clocks go back
    [InlineData("2026-10-25T02:00:00")] // Clocks have gone back
    public void Input_time_and_LondonTime_match(string input)
    {
        // Arrange
        DateTime inputDateTime = ParseInput(input);

        // Act
        DateTimeOffset londonTime = inputDateTime.ToLondonTime();

        // Assert
        londonTime.DateTime.ShouldBe(inputDateTime);
    }

    [Theory]
    [InlineData("2026-03-29T02:00:00")]
    [InlineData("2026-07-15T17:00:00")]
    [InlineData("2026-07-15T00:00:00")]
    [InlineData("2026-10-25T00:59:00")]
    public void LondonTime_has_an_hour_offset_during_British_Summer_Time(string input)
    {
        // Arrange
        DateTime inputDateTime = ParseInput(input);

        // Act
        DateTimeOffset londonTime = inputDateTime.ToLondonTime();

        // Assert
        londonTime.Offset.ShouldBe(TimeSpan.FromHours(1));
    }

    [Theory]
    [InlineData("2026-01-15T17:00:00")]
    [InlineData("2026-03-29T00:59:00")]
    [InlineData("2026-10-25T02:00:00")]
    public void LondonTime_does_not_have_an_offset_outside_of_British_Summer_Time(string input)
    {
        // Arrange
        DateTime inputDateTime = ParseInput(input);

        // Act
        DateTimeOffset londonTime = inputDateTime.ToLondonTime();

        // Assert
        londonTime.Offset.ShouldBe(TimeSpan.FromHours(0));
    }

    private static DateTime ParseInput(string value)
    {
        return DateTime.Parse(value, CultureInfo.InvariantCulture);
    }
}
