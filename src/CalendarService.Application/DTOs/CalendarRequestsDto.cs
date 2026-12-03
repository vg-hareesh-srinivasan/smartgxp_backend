namespace CalendarService.Application.DTOs;

public sealed class CreateCalendarRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public List<string> WorkingDays { get; set; } = [];
    public string? FirstDayOfWeek { get; set; }
    public int Year { get; set; }
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
    public bool IsAlertUser { get; set; }
    public List<string>? AlertRecipients { get; set; }
    public int AlertBeforeDays { get; set; } = 1;
    public int AlertFrequency { get; set; } = 2;
    public bool IsApprovalRequired { get; set; }
    public string? Comments { get; set; }
    public List<HolidayDto> Holidays { get; set; } = [];
}

public sealed class UpdateCalendarRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public List<string> WorkingDays { get; set; } = [];
    public string? FirstDayOfWeek { get; set; }
    public int Year { get; set; }
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
    public bool? IsAlertUser { get; set; }
    public List<string>? AlertRecipients { get; set; }
    public int? AlertBeforeDays { get; set; }
    public int? AlertFrequency { get; set; }
    public bool? IsApprovalRequired { get; set; }
    public string? Comments { get; set; }
    public List<HolidayDto> Holidays { get; set; } = [];
}

public sealed class InheritCalendarRequestDto
{
    public string SourceCalendarId { get; set; } = string.Empty;
}
