using CalendarService.Application.DTOs;

namespace CalendarService.Application.Interfaces;

public interface ICalendarService
{
    Task<IReadOnlyList<CalendarResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CalendarResponseDto>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<CalendarResponseDto> GetByCalendarIdAsync(string calendarId, CancellationToken cancellationToken = default);
    Task<CalendarResponseDto> CreateAsync(CreateCalendarRequestDto request, CancellationToken cancellationToken = default);
    Task<CalendarResponseDto> UpdateAsync(string calendarId, UpdateCalendarRequestDto request, CancellationToken cancellationToken = default);
    Task<CalendarResponseDto> InheritAsync(string calendarId, InheritCalendarRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(string calendarId, CancellationToken cancellationToken = default);
}
