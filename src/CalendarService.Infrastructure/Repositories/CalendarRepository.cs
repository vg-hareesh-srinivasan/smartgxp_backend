using CalendarService.Domain.Entities;
using CalendarService.Domain.Enums;
using CalendarService.Domain.Repositories;
using CalendarService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CalendarService.Infrastructure.Repositories;

public sealed class CalendarRepository(CalendarDbContext dbContext) : ICalendarRepository
{
    public async Task<IReadOnlyList<Calendar>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Calendars
            .AsNoTracking()
            .Include(c => c.Holidays)
            .OrderByDescending(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Calendar>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var activeStatus = CalendarStatus.Active.ToStatusKey();
        return await dbContext.Calendars
            .AsNoTracking()
            .Include(c => c.Holidays)
            .Where(c => c.StatusKey == activeStatus)
            .OrderByDescending(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Calendar?> GetByUniqueIdAsync(string uniqueId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Calendars
            .Include(c => c.Holidays)
            .FirstOrDefaultAsync(c => c.UniqueId == uniqueId, cancellationToken);
    }

    public async Task<Calendar?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Calendars
            .Include(c => c.Holidays)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        var query = dbContext.Calendars.AsNoTracking()
            .Where(c => c.Name.ToLower() == normalized);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetUniqueIdsForYearAsync(int year, CancellationToken cancellationToken = default)
    {
        return await dbContext.Calendars
            .AsNoTracking()
            .Where(c => c.Year == year)
            .Select(c => c.UniqueId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Calendar calendar, CancellationToken cancellationToken = default)
    {
        await dbContext.Calendars.AddAsync(calendar, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Calendar calendar, CancellationToken cancellationToken = default)
    {
        dbContext.Calendars.Update(calendar);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Calendar calendar, CancellationToken cancellationToken = default)
    {
        dbContext.Calendars.Remove(calendar);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
