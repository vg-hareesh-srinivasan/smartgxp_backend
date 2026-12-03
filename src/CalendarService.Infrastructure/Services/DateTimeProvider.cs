using System.Globalization;
using CalendarService.Application.Interfaces;

namespace CalendarService.Infrastructure.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    private static readonly TimeZoneInfo IstTimeZone = ResolveIstTimeZone();

    public DateTime UtcNow => DateTime.UtcNow;

    public string FormatTimestampIst(DateTime utcDateTime)
    {
        var normalizedUtc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        var ist = TimeZoneInfo.ConvertTimeFromUtc(normalizedUtc, IstTimeZone);
        return $"{ist.ToString("yyyy-MM-dd hh:mm:ss tt", CultureInfo.InvariantCulture)} IST";
    }

    private static TimeZoneInfo ResolveIstTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        }
    }
}
