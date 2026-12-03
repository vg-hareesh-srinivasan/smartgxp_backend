using System.Globalization;
using CalendarService.Application.DTOs;
using CalendarService.Application.Interfaces;
using CalendarService.Application.Options;
using CalendarService.Domain.Entities;
using CalendarService.Domain.Enums;
using CalendarService.Domain.Exceptions;
using CalendarService.Domain.Repositories;
using FluentValidation;
using Microsoft.Extensions.Options;
using CalendarEntity = CalendarService.Domain.Entities.Calendar;

namespace CalendarService.Application.Services;

public sealed class CalendarApplicationService(
    ICalendarRepository repository,
    ICalendarIdGenerator idGenerator,
    IDateTimeProvider dateTimeProvider,
    IOptions<CalendarDefaultsOptions> defaultsOptions,
    IValidator<CreateCalendarRequestDto> createValidator,
    IValidator<UpdateCalendarRequestDto> updateValidator,
    IValidator<InheritCalendarRequestDto> inheritValidator) : ICalendarService
{
    private readonly CalendarDefaultsOptions _defaults = defaultsOptions.Value;

    public async Task<IReadOnlyList<CalendarResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var calendars = await repository.GetAllAsync(cancellationToken);
        return calendars.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<CalendarResponseDto>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var calendars = await repository.GetActiveAsync(cancellationToken);
        return calendars.Select(MapToDto).ToList();
    }

    public async Task<CalendarResponseDto> GetByCalendarIdAsync(string calendarId, CancellationToken cancellationToken = default)
    {
        var calendar = await repository.GetByUniqueIdAsync(calendarId, cancellationToken)
            ?? throw new CalendarNotFoundException(calendarId);

        return MapToDto(calendar);
    }

    public async Task<CalendarResponseDto> CreateAsync(CreateCalendarRequestDto request, CancellationToken cancellationToken = default)
    {
        await ValidateAndThrowAsync(createValidator, request, cancellationToken);

        var nameExists = await repository.ExistsByNameAsync(request.Name.Trim(), null, cancellationToken);
        if (nameExists)
        {
            throw new DomainValidationException($"A calendar named '{request.Name.Trim()}' already exists.");
        }

        var existingIds = await repository.GetUniqueIdsForYearAsync(request.Year, cancellationToken);
        var uniqueId = idGenerator.GenerateNextUniqueId(existingIds, request.Year);

        var status = CalendarStatusExtensions.ParseStatusKey(request.Status);
        var startTime = TimeOnly.Parse(request.StartTime.Trim(), CultureInfo.InvariantCulture);
        var endTime = TimeOnly.Parse(request.EndTime.Trim(), CultureInfo.InvariantCulture);
        var nowUtc = dateTimeProvider.UtcNow;

        var calendar = CalendarEntity.Create(
            tenantId: _defaults.TenantId,
            siteId: _defaults.SiteId,
            createdBy: _defaults.DefaultUserId,
            uniqueId: uniqueId,
            name: request.Name,
            description: request.Description,
            status: status,
            workingDays: request.WorkingDays,
            year: request.Year,
            startTime: startTime,
            endTime: endTime,
            nowUtc: nowUtc,
            isAlertUser: request.IsAlertUser,
            alertRecipients: ParseRecipientIds(request.AlertRecipients),
            alertBeforeDays: request.AlertBeforeDays,
            alertFrequency: request.AlertFrequency,
            isApprovalRequired: request.IsApprovalRequired,
            comments: request.Comments,
            firstDayOfWeek: request.FirstDayOfWeek ?? nameof(CalendarDayOfWeek.Monday),
            createdOnTimezoneId: _defaults.TimezoneId);

        calendar.ReplaceHolidays(MapHolidays(uniqueId, request.Holidays, nowUtc));

        await repository.AddAsync(calendar, cancellationToken);
        return MapToDto(calendar);
    }

    public async Task<CalendarResponseDto> UpdateAsync(string calendarId, UpdateCalendarRequestDto request, CancellationToken cancellationToken = default)
    {
        await ValidateAndThrowAsync(updateValidator, request, cancellationToken);

        var calendar = await repository.GetByUniqueIdAsync(calendarId, cancellationToken)
            ?? throw new CalendarNotFoundException(calendarId);

        var nameExists = await repository.ExistsByNameAsync(request.Name.Trim(), calendar.Id, cancellationToken);
        if (nameExists)
        {
            throw new DomainValidationException($"A calendar named '{request.Name.Trim()}' already exists.");
        }

        var targetStatus = CalendarStatusExtensions.ParseStatusKey(request.Status);
        var startTime = TimeOnly.Parse(request.StartTime.Trim(), CultureInfo.InvariantCulture);
        var endTime = TimeOnly.Parse(request.EndTime.Trim(), CultureInfo.InvariantCulture);
        var nowUtc = dateTimeProvider.UtcNow;

        calendar.Update(
            name: request.Name,
            description: request.Description,
            targetStatus: targetStatus,
            workingDays: request.WorkingDays,
            year: request.Year,
            startTime: startTime,
            endTime: endTime,
            modifiedBy: _defaults.DefaultUserId,
            modifiedOnUtc: nowUtc,
            isAlertUser: request.IsAlertUser,
            alertRecipients: request.AlertRecipients is null ? null : ParseRecipientIds(request.AlertRecipients),
            alertBeforeDays: request.AlertBeforeDays,
            alertFrequency: request.AlertFrequency,
            isApprovalRequired: request.IsApprovalRequired,
            comments: request.Comments);

        calendar.ReplaceHolidays(MapHolidays(calendar.UniqueId, request.Holidays, nowUtc));

        await repository.UpdateAsync(calendar, cancellationToken);
        return MapToDto(calendar);
    }

    public async Task<CalendarResponseDto> InheritAsync(string calendarId, InheritCalendarRequestDto request, CancellationToken cancellationToken = default)
    {
        await ValidateAndThrowAsync(inheritValidator, request, cancellationToken);

        var target = await repository.GetByUniqueIdAsync(calendarId, cancellationToken)
            ?? throw new CalendarNotFoundException(calendarId);

        var source = await repository.GetByUniqueIdAsync(request.SourceCalendarId, cancellationToken)
            ?? throw new CalendarNotFoundException(request.SourceCalendarId);

        target.InheritFrom(source, _defaults.DefaultUserId, dateTimeProvider.UtcNow);
        await repository.UpdateAsync(target, cancellationToken);

        return MapToDto(target);
    }

    public async Task DeleteAsync(string calendarId, CancellationToken cancellationToken = default)
    {
        var calendar = await repository.GetByUniqueIdAsync(calendarId, cancellationToken)
            ?? throw new CalendarNotFoundException(calendarId);

        await repository.DeleteAsync(calendar, cancellationToken);
    }

    private CalendarResponseDto MapToDto(CalendarEntity calendar) => new()
    {
        Id = calendar.Id,
        CalendarId = calendar.UniqueId,
        Name = calendar.Name,
        Description = calendar.Description ?? string.Empty,
        Status = calendar.StatusKey,
        WorkingDays = [.. calendar.WorkingDays],
        FirstDayOfWeek = calendar.FirstDayOfWeek ?? nameof(CalendarDayOfWeek.Monday),
        Year = calendar.Year,
        StartTime = calendar.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        EndTime = calendar.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        CreatedOn = dateTimeProvider.FormatTimestampIst(calendar.CreatedOn),
        LastModifiedOn = dateTimeProvider.FormatTimestampIst(calendar.ModifiedOn),
        IsInherited = calendar.IsInherited,
        InheritedFromId = calendar.InheritedFromId,
        IsAlertUser = calendar.IsAlertUser,
        AlertRecipients = (calendar.AlertRecipientId ?? []).Select(id => id.ToString(CultureInfo.InvariantCulture)).ToList(),
        AlertBeforeDays = calendar.AlertBeforeDays ?? 1,
        AlertFrequency = calendar.AlertFrequency ?? 2,
        IsApprovalRequired = calendar.IsApprovalRequired,
        VersionNo = (calendar.VersionNo ?? 1).ToString($"D{Math.Max(1, calendar.VersionNoLength)}", CultureInfo.InvariantCulture),
        Comments = calendar.Comments,
        Holidays = calendar.Holidays
            .OrderBy(h => h.StartDate)
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                CalendarId = h.CalendarUniqueId,
                Date = h.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Name = h.HolidayName,
                Type = HolidayTypeExtensions.IsValidHolidayType(h.Remarks) ? h.Remarks! : nameof(HolidayType.Public)
            })
            .ToList()
    };

    private IEnumerable<CalendarHoliday> MapHolidays(string calendarUniqueId, IEnumerable<HolidayDto>? holidays, DateTime nowUtc) =>
        (holidays ?? []).Select(h => new CalendarHoliday(
            _defaults.TenantId,
            _defaults.SiteId,
            calendarUniqueId,
            h.Date,
            h.Name,
            h.Type,
            _defaults.DefaultUserId,
            nowUtc));

    private static List<int> ParseRecipientIds(IEnumerable<string>? recipients)
    {
        var ids = new List<int>();
        if (recipients is null) return ids;
        foreach (var item in recipients)
        {
            if (int.TryParse(item?.Trim(), out var id))
            {
                ids.Add(id);
            }
        }
        return ids;
    }

    private static async Task ValidateAndThrowAsync<T>(
        IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (result.IsValid) return;

        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        throw new DomainValidationException(
            result.Errors.First().ErrorMessage,
            errors);
    }
}
