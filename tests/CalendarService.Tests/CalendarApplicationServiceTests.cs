using CalendarService.Application.DTOs;
using CalendarService.Application.Options;
using CalendarService.Application.Services;
using CalendarService.Application.Validators;
using CalendarService.Domain.Exceptions;
using CalendarService.Infrastructure.Persistence;
using CalendarService.Infrastructure.Repositories;
using CalendarService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CalendarService.Tests;

public sealed class CalendarApplicationServiceTests
{
    private static CalendarApplicationService CreateSut(out CalendarDbContext dbContext)
    {
        var options = new DbContextOptionsBuilder<CalendarDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        dbContext = new CalendarDbContext(options);
        var repository = new CalendarRepository(dbContext);
        var idGenerator = new CalendarIdGenerator();
        var dateTimeProvider = new DateTimeProvider();
        var defaults = Options.Create(new CalendarDefaultsOptions());

        return new CalendarApplicationService(
            repository,
            idGenerator,
            dateTimeProvider,
            defaults,
            new CreateCalendarRequestValidator(),
            new UpdateCalendarRequestValidator(),
            new InheritCalendarRequestValidator());
    }

    [Fact]
    public async Task CreateGetUpdateDelete_FullLifecycle_WorksEndToEnd()
    {
        var sut = CreateSut(out var dbContext);
        await using var _ = dbContext;

        var created = await sut.CreateAsync(new CreateCalendarRequestDto
        {
            Name = "Hyderabad Shift A",
            Description = "Primary manufacturing shift",
            Status = "Draft",
            WorkingDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
            Year = 2026,
            StartTime = "09:00",
            EndTime = "18:00",
            Holidays =
            [
                new HolidayDto { Date = "2026-08-15", Name = "Independence Day", Type = "Public" }
            ]
        });

        Assert.Equal("CAL-2026-0001.001", created.CalendarId);
        Assert.Equal("Draft", created.Status);
        Assert.Single(created.Holidays);
        Assert.EndsWith("IST", created.CreatedOn);

        var all = await sut.GetAllAsync();
        Assert.Single(all);

        var updated = await sut.UpdateAsync(created.CalendarId, new UpdateCalendarRequestDto
        {
            Name = "Hyderabad Shift A",
            Description = "Updated shift",
            Status = "Active",
            WorkingDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
            Year = 2026,
            StartTime = "08:00",
            EndTime = "17:00",
            Holidays = []
        });

        Assert.Equal("Active", updated.Status);
        Assert.Equal(6, updated.WorkingDays.Count);
        Assert.Empty(updated.Holidays);

        var active = await sut.GetActiveAsync();
        Assert.Single(active);

        await sut.DeleteAsync(created.CalendarId);
        var remaining = await sut.GetAllAsync();
        Assert.Empty(remaining);
    }

    [Fact]
    public async Task Create_DuplicateName_ThrowsDomainValidationException()
    {
        var sut = CreateSut(out var dbContext);
        await using var _ = dbContext;

        var dto = new CreateCalendarRequestDto
        {
            Name = "Unique Calendar",
            Description = "Desc",
            Status = "Active",
            WorkingDays = ["Monday"],
            Year = 2026,
            StartTime = "09:00",
            EndTime = "18:00"
        };

        await sut.CreateAsync(dto);
        await Assert.ThrowsAsync<DomainValidationException>(() => sut.CreateAsync(dto));
    }
}
