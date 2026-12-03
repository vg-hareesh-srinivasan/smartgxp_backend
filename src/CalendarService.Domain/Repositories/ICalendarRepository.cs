using CalendarService.Domain.Entities;

namespace CalendarService.Domain.Repositories;

public interface ICalendarRepository
{
    Task<IReadOnlyList<Calendar>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Calendar>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<Calendar?> GetByUniqueIdAsync(string uniqueId, CancellationToken cancellationToken = default);
    Task<Calendar?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetUniqueIdsForYearAsync(int year, CancellationToken cancellationToken = default);
    Task AddAsync(Calendar calendar, CancellationToken cancellationToken = default);
    Task UpdateAsync(Calendar calendar, CancellationToken cancellationToken = default);
    Task DeleteAsync(Calendar calendar, CancellationToken cancellationToken = default);
}
