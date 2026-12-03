using System.Globalization;
using SchoolAccount.Collect.Application.Helpers;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Helpers;

public class LondonTimeTests
{
    [Theory]
    [InlineData("2026-01-15T12:00:00Z")] // Winter (GMT)
    [InlineData("2026-03-29T00:59:00Z")] // Just before clocks go forward
    [InlineData("2026-10-25T01:00:00Z")] // Clocks go back
    [InlineData("2026-07-15T12:00:00Z")] // Summer (BST)
    [InlineData("2026-03-29T01:00:00Z")] // Clocks go forward
    [InlineData("2026-10-25T00:59:00Z")] // Just before clocks go back
    public void Utc_time_and_LondonTime_match(string utcInput)
    {
        // Arrange
        DateTime utcDateTime = ParseUtc(utcInput);

        // Act
        DateTimeOffset londonTime = utcDateTime.ToLondonTime();

        // Assert
        londonTime.DateTime.ShouldBe(DateTime.Parse(utcInput, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("2026-07-15T12:00:00Z")]
    [InlineData("2026-03-29T01:00:00Z")]
    [InlineData("2026-10-25T00:59:00Z")]
    public void LondonTime_has_an_hour_offset_during_British_Summer_Time(string utcInput)
    {
        // Arrange
        DateTime utcDateTime = ParseUtc(utcInput);

        // Act
        DateTimeOffset londonTime = utcDateTime.ToLondonTime();

        // Assert
        londonTime.Offset.ShouldBe(TimeSpan.FromHours(1));
    }

    [Theory]
    [InlineData("2026-01-15T12:00:00Z")]
    [InlineData("2026-03-29T00:59:00Z")]
    [InlineData("2026-10-25T01:00:00Z")]
    public void LondonTime_does_not_have_an_offset_outside_of_British_Summer_Time(string utcInput)
    {
        // Arrange
        DateTime utcDateTime = ParseUtc(utcInput);

        // Act
        DateTimeOffset londonTime = utcDateTime.ToLondonTime();

        // Assert
        londonTime.Offset.ShouldBe(TimeSpan.FromHours(0));
    }

    private static DateTime ParseUtc(string value)
    {
        return DateTime.Parse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal
        );
    }
}
