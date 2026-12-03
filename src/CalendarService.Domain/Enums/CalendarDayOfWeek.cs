namespace CalendarService.Domain.Enums;

public enum CalendarDayOfWeek
{
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday
}

public static class CalendarDayOfWeekExtensions
{
    private static readonly HashSet<string> ValidDayNames = new(StringComparer.Ordinal)
    {
        nameof(CalendarDayOfWeek.Sunday),
        nameof(CalendarDayOfWeek.Monday),
        nameof(CalendarDayOfWeek.Tuesday),
        nameof(CalendarDayOfWeek.Wednesday),
        nameof(CalendarDayOfWeek.Thursday),
        nameof(CalendarDayOfWeek.Friday),
        nameof(CalendarDayOfWeek.Saturday)
    };

    public static bool IsValidDayName(string? day) =>
        !string.IsNullOrWhiteSpace(day) && ValidDayNames.Contains(day.Trim());
}
