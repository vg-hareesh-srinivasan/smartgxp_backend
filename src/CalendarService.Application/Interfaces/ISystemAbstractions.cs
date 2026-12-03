namespace CalendarService.Application.Interfaces;

public interface ICalendarIdGenerator
{
    string GenerateNextUniqueId(IEnumerable<string> existingUniqueIds, int year);
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    string FormatTimestampIst(DateTime utcDateTime);
}
