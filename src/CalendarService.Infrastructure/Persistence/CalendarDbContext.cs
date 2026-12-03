using CalendarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalendarService.Infrastructure.Persistence;

public sealed class CalendarDbContext(DbContextOptions<CalendarDbContext> options) : DbContext(options)
{
    public const string SchemaName = "scheduler_manager";

    public DbSet<Calendar> Calendars => Set<Calendar>();
    public DbSet<CalendarHoliday> CalendarHolidays => Set<CalendarHoliday>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CalendarDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
