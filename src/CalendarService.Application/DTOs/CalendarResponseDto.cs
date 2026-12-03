namespace CalendarService.Application.DTOs;

public sealed class CalendarResponseDto
{
    public long Id { get; set; }
    public string CalendarId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public List<string> WorkingDays { get; set; } = [];
    public string FirstDayOfWeek { get; set; } = "Monday";
    public int Year { get; set; }
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
    public string CreatedOn { get; set; } = string.Empty;
    public string LastModifiedOn { get; set; } = string.Empty;
    public bool IsInherited { get; set; }
    public long? InheritedFromId { get; set; }
    public bool IsAlertUser { get; set; }
    public List<string> AlertRecipients { get; set; } = [];
    public int AlertBeforeDays { get; set; }
    public int AlertFrequency { get; set; }
    public bool IsApprovalRequired { get; set; }
    public string VersionNo { get; set; } = "001";
    public string? Comments { get; set; }
    public List<HolidayDto> Holidays { get; set; } = [];
}
