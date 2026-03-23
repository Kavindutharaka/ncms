namespace NCMS.Core;

/// <summary>
/// Provides current date/time in Sri Lanka Standard Time (UTC+5:30).
/// </summary>
public static class LkTime
{
    private static readonly TimeZoneInfo _tz =
        TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Sri Lanka Standard Time" : "Asia/Colombo");

    /// <summary>Current date and time in Sri Lanka (UTC+5:30).</summary>
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _tz);

    /// <summary>Today's date in Sri Lanka (no time component).</summary>
    public static DateTime Today => Now.Date;
}
