using CalendarService.Domain.Entities;
using CalendarService.Domain.Enums;
using CalendarService.Domain.Exceptions;

namespace CalendarService.Tests;

public sealed class CalendarDomainTests
{
    [Fact]
    public void Create_WithValidData_SetsPropertiesAndSearchText()
    {
        var now = new DateTime(2026, 12, 2, 4, 0, 0, DateTimeKind.Utc);
        var calendar = Calendar.Create(
            tenantId: 1,
            siteId: 1,
            createdBy: 1,
            uniqueId: "CAL-2026-0001.001",
            name: "Master GxP Calendar",
            description: "Annual manufacturing calendar",
            status: CalendarStatus.Draft,
            workingDays: ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
            year: 2026,
            startTime: new TimeOnly(9, 0),
            endTime: new TimeOnly(18, 0),
            nowUtc: now);

        Assert.Equal("Master GxP Calendar", calendar.Name);
        Assert.Equal("CAL-2026-0001.001", calendar.UniqueId);
        Assert.Equal("Draft", calendar.StatusKey);
        Assert.Equal(1, calendar.VersionNo);
        Assert.Contains("Master GxP Calendar", calendar.SearchText);
    }

    [Fact]
    public void Create_WithEndTimeBeforeStartTime_ThrowsDomainValidationException()
    {
        var now = DateTime.UtcNow;
        Assert.Throws<DomainValidationException>(() =>
            Calendar.Create(
                tenantId: 1,
                siteId: 1,
                createdBy: 1,
                uniqueId: "CAL-2026-0001.001",
                name: "Invalid Hours",
                description: "Bad hours",
                status: CalendarStatus.Draft,
                workingDays: ["Monday"],
                year: 2026,
                startTime: new TimeOnly(18, 0),
                endTime: new TimeOnly(9, 0),
                nowUtc: now));
    }

    [Fact]
    public void InheritFrom_ActiveCalendar_CopiesSettingsAndHolidaysWhilePreservingNameUniqueIdAndDraftStatus()
    {
        var now = DateTime.UtcNow;
        var source = Calendar.Create(
            tenantId: 1,
            siteId: 1,
            createdBy: 1,
            uniqueId: "CAL-2026-0001.001",
            name: "Source Active",
            description: "Master schedule",
            status: CalendarStatus.Active,
            workingDays: ["Monday", "Tuesday", "Wednesday", "Thursday"],
            year: 2026,
            startTime: new TimeOnly(8, 30),
            endTime: new TimeOnly(17, 30),
            nowUtc: now);
        source.ReplaceHolidays([new CalendarHoliday(1, 1, "CAL-2026-0001.001", "2026-01-26", "Republic Day", "Public", 1, now)]);

        var target = Calendar.Create(
            tenantId: 1,
            siteId: 1,
            createdBy: 1,
            uniqueId: "CAL-2026-0002.001",
            name: "Draft Target",
            description: "Initial draft",
            status: CalendarStatus.Draft,
            workingDays: ["Monday"],
            year: 2026,
            startTime: new TimeOnly(9, 0),
            endTime: new TimeOnly(18, 0),
            nowUtc: now);

        target.InheritFrom(source, 2, now.AddMinutes(5));

        Assert.Equal("Draft Target", target.Name);
        Assert.Equal("CAL-2026-0002.001", target.UniqueId);
        Assert.Equal("Draft", target.StatusKey);
        Assert.True(target.IsInherited);
        Assert.Equal("Master schedule", target.Description);
        Assert.Equal(4, target.WorkingDays.Count);
        Assert.Equal(new TimeOnly(8, 30), target.StartTime);
        Assert.Single(target.Holidays);
        Assert.Equal("CAL-2026-0002.001", target.Holidays.First().CalendarUniqueId);
    }
}
