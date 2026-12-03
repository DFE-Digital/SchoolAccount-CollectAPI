namespace SchoolAccount.Collect.Application.Helpers;

public static class LondonTime
{
    private static readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById(
        "Europe/London"
    );

    public static DateTimeOffset ToLondonTime(this DateTime value) =>
        TimeZoneInfo.ConvertTime(new DateTimeOffset(value), _zone);
}
