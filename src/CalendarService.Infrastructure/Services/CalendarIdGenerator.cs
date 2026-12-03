using System.Text.RegularExpressions;
using CalendarService.Application.Interfaces;

namespace CalendarService.Infrastructure.Services;

public sealed partial class CalendarIdGenerator : ICalendarIdGenerator
{
    [GeneratedRegex(@"^CAL-(\d{4})-(\d{4})\.(\d{3})$", RegexOptions.Compiled)]
    private static partial Regex CalendarIdPattern();

    public string GenerateNextUniqueId(IEnumerable<string> existingUniqueIds, int year)
    {
        var maxSerial = 0;
        foreach (var id in existingUniqueIds)
        {
            var match = CalendarIdPattern().Match(id ?? string.Empty);
            if (match.Success && int.TryParse(match.Groups[2].Value, out var serial) && serial > maxSerial)
            {
                maxSerial = serial;
            }
        }

        var nextSerial = maxSerial + 1;
        return $"CAL-{year}-{nextSerial:0000}.001";
    }
}
