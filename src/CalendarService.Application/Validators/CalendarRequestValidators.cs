using System.Globalization;
using CalendarService.Application.DTOs;
using CalendarService.Domain.Enums;
using FluentValidation;
using CalendarEntity = CalendarService.Domain.Entities.Calendar;

namespace CalendarService.Application.Validators;

public sealed class HolidayDtoValidator : AbstractValidator<HolidayDto>
{
    public HolidayDtoValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Holiday date is required.")
            .Must(BeValidIsoDate).WithMessage("Holiday date must be in YYYY-MM-DD format.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Holiday name is required.")
            .MaximumLength(100).WithMessage("Holiday name must not exceed 100 characters.");

        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(HolidayTypeExtensions.IsValidHolidayType)
            .WithMessage("Holiday type must be Public, Company, or Optional.");
    }

    private static bool BeValidIsoDate(string? date) =>
        DateOnly.TryParseExact(date?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}

public sealed class CreateCalendarRequestValidator : AbstractValidator<CreateCalendarRequestDto>
{
    public CreateCalendarRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Calendar Name is required.")
            .MaximumLength(CalendarEntity.NameMaxLength)
            .WithMessage($"Calendar Name must not exceed {CalendarEntity.NameMaxLength} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(CalendarEntity.DescriptionMaxLength)
            .WithMessage($"Description must not exceed {CalendarEntity.DescriptionMaxLength} characters.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => CalendarStatusExtensions.TryParseStatusKey(s, out _))
            .WithMessage("Status must be Active, Draft, WIP, Pending Review, or Terminate.");

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100)
            .WithMessage("Year must be between 2000 and 2100.");

        RuleFor(x => x.WorkingDays)
            .NotNull().NotEmpty().WithMessage("At least one working day must be selected.");

        RuleForEach(x => x.WorkingDays)
            .Must(CalendarDayOfWeekExtensions.IsValidDayName)
            .WithMessage("WorkingDays contains an invalid day of week.");

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .Must(BeValidTime).WithMessage("StartTime must be a valid time (HH:mm).");

        RuleFor(x => x.EndTime)
            .NotEmpty()
            .Must(BeValidTime).WithMessage("EndTime must be a valid time (HH:mm).")
            .Must((dto, endTime) => IsEndAfterStart(dto.StartTime, endTime))
            .WithMessage("EndTime must be after StartTime.");

        RuleFor(x => x.AlertBeforeDays)
            .GreaterThanOrEqualTo(0).WithMessage("AlertBeforeDays cannot be negative.");

        RuleFor(x => x.AlertFrequency)
            .GreaterThanOrEqualTo(0).WithMessage("AlertFrequency cannot be negative.");

        RuleForEach(x => x.Holidays).SetValidator(new HolidayDtoValidator());
    }

    internal static bool BeValidTime(string? value) =>
        TimeOnly.TryParse(value?.Trim(), CultureInfo.InvariantCulture, out _);

    internal static bool IsEndAfterStart(string? startValue, string? endValue)
    {
        if (!TimeOnly.TryParse(startValue?.Trim(), CultureInfo.InvariantCulture, out var start)) return true;
        if (!TimeOnly.TryParse(endValue?.Trim(), CultureInfo.InvariantCulture, out var end)) return true;
        return end > start;
    }
}

public sealed class UpdateCalendarRequestValidator : AbstractValidator<UpdateCalendarRequestDto>
{
    public UpdateCalendarRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Calendar Name is required.")
            .MaximumLength(CalendarEntity.NameMaxLength)
            .WithMessage($"Calendar Name must not exceed {CalendarEntity.NameMaxLength} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(CalendarEntity.DescriptionMaxLength)
            .WithMessage($"Description must not exceed {CalendarEntity.DescriptionMaxLength} characters.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => CalendarStatusExtensions.TryParseStatusKey(s, out _))
            .WithMessage("Status must be Active, Draft, WIP, Pending Review, or Terminate.");

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100)
            .WithMessage("Year must be between 2000 and 2100.");

        RuleFor(x => x.WorkingDays)
            .NotNull().NotEmpty().WithMessage("At least one working day must be selected.");

        RuleForEach(x => x.WorkingDays)
            .Must(CalendarDayOfWeekExtensions.IsValidDayName)
            .WithMessage("WorkingDays contains an invalid day of week.");

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .Must(CreateCalendarRequestValidator.BeValidTime)
            .WithMessage("StartTime must be a valid time (HH:mm).");

        RuleFor(x => x.EndTime)
            .NotEmpty()
            .Must(CreateCalendarRequestValidator.BeValidTime)
            .WithMessage("EndTime must be a valid time (HH:mm).")
            .Must((dto, endTime) => CreateCalendarRequestValidator.IsEndAfterStart(dto.StartTime, endTime))
            .WithMessage("EndTime must be after StartTime.");

        RuleFor(x => x.AlertBeforeDays)
            .GreaterThanOrEqualTo(0).When(x => x.AlertBeforeDays.HasValue)
            .WithMessage("AlertBeforeDays cannot be negative.");

        RuleFor(x => x.AlertFrequency)
            .GreaterThanOrEqualTo(0).When(x => x.AlertFrequency.HasValue)
            .WithMessage("AlertFrequency cannot be negative.");

        RuleForEach(x => x.Holidays).SetValidator(new HolidayDtoValidator());
    }
}

public sealed class InheritCalendarRequestValidator : AbstractValidator<InheritCalendarRequestDto>
{
    public InheritCalendarRequestValidator()
    {
        RuleFor(x => x.SourceCalendarId)
            .NotEmpty().WithMessage("SourceCalendarId is required.");
    }
}
