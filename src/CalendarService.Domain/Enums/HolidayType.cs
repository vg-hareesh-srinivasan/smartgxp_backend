namespace CalendarService.Domain.Enums;

public enum HolidayType
{
    Public,
    Company,
    Optional
}

public static class HolidayTypeExtensions
{
    private static readonly HashSet<string> ValidTypes = new(StringComparer.Ordinal)
    {
        nameof(HolidayType.Public),
        nameof(HolidayType.Company),
        nameof(HolidayType.Optional)
    };

    public static bool IsValidHolidayType(string? type) =>
        !string.IsNullOrWhiteSpace(type) && ValidTypes.Contains(type.Trim());
}
