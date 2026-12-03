namespace CalendarService.Domain.Enums;

public enum CalendarStatus
{
    Active,
    Draft,
    WIP,
    PendingReview,
    Terminate
}

public static class CalendarStatusExtensions
{
    public static string ToStatusKey(this CalendarStatus status) => status switch
    {
        CalendarStatus.Active => "Active",
        CalendarStatus.Draft => "Draft",
        CalendarStatus.WIP => "WIP",
        CalendarStatus.PendingReview => "Pending Review",
        CalendarStatus.Terminate => "Terminate",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unsupported calendar status.")
    };

    public static CalendarStatus ParseStatusKey(string? statusKey)
    {
        return statusKey?.Trim() switch
        {
            "Active" => CalendarStatus.Active,
            "Draft" => CalendarStatus.Draft,
            "WIP" => CalendarStatus.WIP,
            "Pending Review" => CalendarStatus.PendingReview,
            "PendingReview" => CalendarStatus.PendingReview,
            "Terminate" => CalendarStatus.Terminate,
            _ => throw new ArgumentException($"Invalid calendar status '{statusKey}'.", nameof(statusKey))
        };
    }

    public static bool TryParseStatusKey(string? statusKey, out CalendarStatus status)
    {
        switch (statusKey?.Trim())
        {
            case "Active":
                status = CalendarStatus.Active;
                return true;
            case "Draft":
                status = CalendarStatus.Draft;
                return true;
            case "WIP":
                status = CalendarStatus.WIP;
                return true;
            case "Pending Review":
            case "PendingReview":
                status = CalendarStatus.PendingReview;
                return true;
            case "Terminate":
                status = CalendarStatus.Terminate;
                return true;
            default:
                status = default;
                return false;
        }
    }
}
