using System.Globalization;
using CalendarService.Domain.Enums;
using CalendarService.Domain.Exceptions;

namespace CalendarService.Domain.Entities;

public sealed class CalendarHoliday
{
    public int Id { get; private set; }
    public int TenantId { get; private set; }
    public int SiteId { get; private set; }
    public string CalendarUniqueId { get; private set; } = string.Empty;
    public string HolidayName { get; private set; } = string.Empty;
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public string? Remarks { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public int CreatedBy { get; private set; }
    public DateTime ModifiedOn { get; private set; }
    public int ModifiedBy { get; private set; }

    private CalendarHoliday()
    {
    }

    public CalendarHoliday(
        int tenantId,
        int siteId,
        string calendarUniqueId,
        string holidayDate,
        string holidayName,
        string holidayType,
        int userId,
        DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(holidayDate) ||
            !DateOnly.TryParseExact(holidayDate.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            throw new DomainValidationException("Holiday date must be in YYYY-MM-DD format.");
        }

        if (string.IsNullOrWhiteSpace(holidayName))
        {
            throw new DomainValidationException("Holiday name is required.");
        }

        var normalizedType = string.IsNullOrWhiteSpace(holidayType)
            ? nameof(HolidayType.Public)
            : holidayType.Trim();

        if (!HolidayTypeExtensions.IsValidHolidayType(normalizedType))
        {
            throw new DomainValidationException($"Invalid holiday type '{holidayType}'.");
        }

        TenantId = tenantId;
        SiteId = siteId;
        CalendarUniqueId = calendarUniqueId;
        StartDate = parsedDate;
        EndDate = parsedDate;
        HolidayName = holidayName.Trim();
        Remarks = normalizedType;
        CreatedOn = nowUtc;
        CreatedBy = userId;
        ModifiedOn = nowUtc;
        ModifiedBy = userId;
    }

    public CalendarHoliday CloneFor(string targetUniqueId, int userId, DateTime nowUtc) =>
        new(TenantId, SiteId, targetUniqueId, StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), HolidayName, Remarks ?? nameof(HolidayType.Public), userId, nowUtc);
}
