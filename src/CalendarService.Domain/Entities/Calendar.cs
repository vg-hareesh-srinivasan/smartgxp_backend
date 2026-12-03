using CalendarService.Domain.Enums;
using CalendarService.Domain.Exceptions;

namespace CalendarService.Domain.Entities;

/// <summary>
/// Aggregate root representing a GxP Calendar mapped to scheduler_manager.calendar.
/// </summary>
public sealed class Calendar
{
    public const int NameMaxLength = 50;
    public const int DescriptionMaxLength = 250;

    private readonly List<CalendarHoliday> _holidays = [];

    public int Id { get; private set; }
    public int TenantId { get; private set; }
    public int SiteId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string UniqueId { get; private set; } = string.Empty;
    public bool IsInherited { get; private set; }
    public int? InheritedFromId { get; private set; }
    public string? Description { get; private set; }
    public int Year { get; private set; }
    public List<string> WorkingDays { get; private set; } = [];
    public string? FirstDayOfWeek { get; private set; } = nameof(CalendarDayOfWeek.Monday);
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public bool IsAlertUser { get; private set; }
    public List<int>? AlertRecipientId { get; private set; }
    public int? AlertBeforeDays { get; private set; }
    public int? AlertFrequency { get; private set; }
    public bool IsApprovalRequired { get; private set; }
    public int? WorkflowId { get; private set; }
    public string StatusKey { get; private set; } = CalendarStatus.Draft.ToStatusKey();
    public string? Comments { get; private set; }
    public bool IsRevised { get; private set; }
    public int? RevisedFromId { get; private set; }
    public int? VersionNo { get; private set; } = 1;
    public string? SearchText { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public int CreatedBy { get; private set; }
    public DateTime ModifiedOn { get; private set; }
    public int ModifiedBy { get; private set; }
    public string? RevisionEffectiveType { get; private set; }
    public DateTime? RevisionEffectiveFrom { get; private set; }
    public bool IsRevisionWip { get; private set; }
    public string? WorkflowStatusKey { get; private set; }
    public string Attachments { get; private set; } = "[]";
    public int VersionNoLength { get; private set; } = 3;
    public int? DraftTransferToUserId { get; private set; }
    public int? DraftTransferFromUserId { get; private set; }
    public DateTime? DraftTransferAlertedOn { get; private set; }
    public int? CreatedOnTimezoneId { get; private set; }

    public IReadOnlyCollection<CalendarHoliday> Holidays => _holidays.AsReadOnly();

    private Calendar()
    {
    }

    public static Calendar Create(
        int tenantId,
        int siteId,
        int createdBy,
        string uniqueId,
        string name,
        string description,
        CalendarStatus status,
        IEnumerable<string> workingDays,
        int year,
        TimeOnly startTime,
        TimeOnly endTime,
        DateTime nowUtc,
        bool isAlertUser = false,
        IEnumerable<int>? alertRecipients = null,
        int? alertBeforeDays = 1,
        int? alertFrequency = 2,
        bool isApprovalRequired = false,
        string? comments = null,
        string firstDayOfWeek = nameof(CalendarDayOfWeek.Monday),
        int? createdOnTimezoneId = null)
    {
        var daysList = ValidateAndNormalize(name, description, workingDays, year, startTime, endTime, alertBeforeDays ?? 0, alertFrequency ?? 0);

        if (string.IsNullOrWhiteSpace(uniqueId))
        {
            throw new DomainValidationException("UniqueId is required.");
        }

        var calendar = new Calendar
        {
            TenantId = tenantId,
            SiteId = siteId,
            Name = name.Trim(),
            UniqueId = uniqueId.Trim(),
            Description = (description ?? string.Empty).Trim(),
            StatusKey = status.ToStatusKey(),
            WorkingDays = daysList,
            FirstDayOfWeek = CalendarDayOfWeekExtensions.IsValidDayName(firstDayOfWeek)
                ? firstDayOfWeek.Trim()
                : nameof(CalendarDayOfWeek.Monday),
            Year = year,
            StartTime = startTime,
            EndTime = endTime,
            IsAlertUser = isAlertUser,
            AlertRecipientId = alertRecipients?.Distinct().ToList(),
            AlertBeforeDays = alertBeforeDays,
            AlertFrequency = alertFrequency,
            IsApprovalRequired = isApprovalRequired,
            Comments = string.IsNullOrWhiteSpace(comments) ? null : comments.Trim(),
            VersionNo = ExtractVersionNo(uniqueId),
            VersionNoLength = 3,
            CreatedOn = nowUtc,
            CreatedBy = createdBy,
            ModifiedOn = nowUtc,
            ModifiedBy = createdBy,
            CreatedOnTimezoneId = createdOnTimezoneId
        };

        calendar.RefreshSearchText();
        return calendar;
    }

    public void Update(
        string name,
        string description,
        CalendarStatus targetStatus,
        IEnumerable<string> workingDays,
        int year,
        TimeOnly startTime,
        TimeOnly endTime,
        int modifiedBy,
        DateTime modifiedOnUtc,
        bool? isAlertUser = null,
        IEnumerable<int>? alertRecipients = null,
        int? alertBeforeDays = null,
        int? alertFrequency = null,
        bool? isApprovalRequired = null,
        string? comments = null)
    {
        var effectiveBeforeDays = alertBeforeDays ?? AlertBeforeDays ?? 0;
        var effectiveFrequency = alertFrequency ?? AlertFrequency ?? 0;
        var daysList = ValidateAndNormalize(name, description, workingDays, year, startTime, endTime, effectiveBeforeDays, effectiveFrequency);

        ValidateStatusTransition(CalendarStatusExtensions.ParseStatusKey(StatusKey), targetStatus);

        Name = name.Trim();
        Description = (description ?? string.Empty).Trim();
        StatusKey = targetStatus.ToStatusKey();
        WorkingDays = daysList;
        Year = year;
        StartTime = startTime;
        EndTime = endTime;

        if (isAlertUser.HasValue)
        {
            IsAlertUser = isAlertUser.Value;
        }

        if (alertRecipients is not null)
        {
            AlertRecipientId = alertRecipients.Distinct().ToList();
        }

        if (alertBeforeDays.HasValue)
        {
            AlertBeforeDays = alertBeforeDays.Value;
        }

        if (alertFrequency.HasValue)
        {
            AlertFrequency = alertFrequency.Value;
        }

        if (isApprovalRequired.HasValue)
        {
            IsApprovalRequired = isApprovalRequired.Value;
        }

        if (comments is not null)
        {
            Comments = string.IsNullOrWhiteSpace(comments) ? null : comments.Trim();
        }

        ModifiedBy = modifiedBy;
        ModifiedOn = modifiedOnUtc;
        RefreshSearchText();
    }

    /// <summary>
    /// Inherits configuration and holidays from an Active source calendar while preserving
    /// this calendar's Name, UniqueId, and Draft status.
    /// </summary>
    public void InheritFrom(Calendar source, int modifiedBy, DateTime modifiedOnUtc)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (source.StatusKey != CalendarStatus.Active.ToStatusKey())
        {
            throw new DomainValidationException("Can only inherit configuration from an Active calendar.");
        }

        Description = source.Description;
        WorkingDays = [.. source.WorkingDays];
        FirstDayOfWeek = source.FirstDayOfWeek;
        Year = source.Year;
        StartTime = source.StartTime;
        EndTime = source.EndTime;
        IsInherited = true;
        InheritedFromId = source.Id > 0 ? source.Id : null;
        StatusKey = CalendarStatus.Draft.ToStatusKey();

        ReplaceHolidays(source.Holidays.Select(h => h.CloneFor(UniqueId, modifiedBy, modifiedOnUtc)));

        ModifiedBy = modifiedBy;
        ModifiedOn = modifiedOnUtc;
        RefreshSearchText();
    }

    public void ReplaceHolidays(IEnumerable<CalendarHoliday> holidays)
    {
        _holidays.Clear();
        if (holidays is null) return;

        foreach (var holiday in holidays)
        {
            _holidays.Add(holiday);
        }
    }

    private static List<string> ValidateAndNormalize(
        string name,
        string description,
        IEnumerable<string> workingDays,
        int year,
        TimeOnly startTime,
        TimeOnly endTime,
        int alertBeforeDays,
        int alertFrequency)
    {
        var trimmedName = (name ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(trimmedName))
        {
            throw new DomainValidationException("Calendar Name is required.");
        }

        if (trimmedName.Length > NameMaxLength)
        {
            throw new DomainValidationException($"Calendar Name must not exceed {NameMaxLength} characters.");
        }

        var trimmedDescription = (description ?? string.Empty).Trim();
        if (trimmedDescription.Length > DescriptionMaxLength)
        {
            throw new DomainValidationException($"Description must not exceed {DescriptionMaxLength} characters.");
        }

        if (year < 2000 || year > 2100)
        {
            throw new DomainValidationException("Year must be between 2000 and 2100.");
        }

        var daysList = (workingDays ?? [])
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d.Trim())
            .Distinct()
            .ToList();

        if (daysList.Count == 0)
        {
            throw new DomainValidationException("At least one working day must be selected.");
        }

        foreach (var day in daysList)
        {
            if (!CalendarDayOfWeekExtensions.IsValidDayName(day))
            {
                throw new DomainValidationException($"Invalid working day '{day}'.");
            }
        }

        if (endTime <= startTime)
        {
            throw new DomainValidationException("End time must be after start time.");
        }

        if (alertBeforeDays < 0)
        {
            throw new DomainValidationException("AlertBeforeDays cannot be negative.");
        }

        if (alertFrequency < 0)
        {
            throw new DomainValidationException("AlertFrequency cannot be negative.");
        }

        return daysList;
    }

    private static void ValidateStatusTransition(CalendarStatus current, CalendarStatus target)
    {
        if (current == CalendarStatus.Terminate && target != CalendarStatus.Terminate)
        {
            throw new DomainValidationException("A terminated calendar cannot transition back to another status.");
        }
    }

    private static int ExtractVersionNo(string uniqueId)
    {
        var dotIdx = uniqueId.LastIndexOf('.');
        if (dotIdx >= 0 && dotIdx < uniqueId.Length - 1 && int.TryParse(uniqueId[(dotIdx + 1)..], out var ver))
        {
            return ver;
        }
        return 1;
    }

    private void RefreshSearchText()
    {
        SearchText = $"{UniqueId} {Name} {Description} {StatusKey}".Trim();
    }
}
