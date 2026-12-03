namespace CalendarService.Domain.Exceptions;

public sealed class CalendarNotFoundException : Exception
{
    public CalendarNotFoundException(string calendarId)
        : base($"Calendar '{calendarId}' was not found.")
    {
    }

    public CalendarNotFoundException(long id)
        : base($"Calendar with id '{id}' was not found.")
    {
    }
}
