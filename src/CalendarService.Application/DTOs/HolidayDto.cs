namespace CalendarService.Application.DTOs;

public sealed class HolidayDto
{
    public long? Id { get; set; }
    public string? CalendarId { get; set; }
    public string Date { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Public";
}
