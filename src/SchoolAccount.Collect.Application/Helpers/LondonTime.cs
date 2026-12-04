namespace SchoolAccount.Collect.Application.Helpers;

public static class LondonTime
{
    private static readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById(
        "Europe/London"
    );

    /// <summary>
    /// Treats the value as a London time (e.g. 17:00 from the database) and adds the
    /// correct offset: +00:00 in winter (GMT) or +01:00 in summer (BST).
    /// </summary>
    public static DateTimeOffset ToLondonTime(this DateTime londonTime)
    {
        var wallClock = DateTime.SpecifyKind(londonTime, DateTimeKind.Unspecified);

        return new DateTimeOffset(wallClock, _zone.GetUtcOffset(wallClock));
    }
}
