namespace CalendarService.Application.Options;

public sealed class CalendarDefaultsOptions
{
    public const string SectionName = "CalendarDefaults";

    public int TenantId { get; set; } = 1;
    public int SiteId { get; set; } = 1;
    public int DefaultUserId { get; set; } = 1;
    public int? TimezoneId { get; set; }
}
