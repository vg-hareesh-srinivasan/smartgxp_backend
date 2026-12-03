using CalendarService.Infrastructure;

namespace CalendarService.Tests;

public sealed class ConnectionStringResolverTests
{
    [Fact]
    public void ResolveEnvironmentPlaceholders_ReplacesVariablesFromLookup()
    {
        var raw = "Host=localhost;Port=5433;Database=sgp-local;Username=postgres;Password=${CALENDAR_DB_PASSWORD}";
        var resolved = DependencyInjection.ResolveEnvironmentPlaceholders(
            raw,
            name => name == "CALENDAR_DB_PASSWORD" ? "super-secret" : null);

        Assert.Equal("Host=localhost;Port=5433;Database=sgp-local;Username=postgres;Password=super-secret", resolved);
    }

    [Fact]
    public void ResolveEnvironmentPlaceholders_MissingVariable_ThrowsInvalidOperationException()
    {
        var raw = "Host=localhost;Port=5433;Database=sgp-local;Username=postgres;Password=${MISSING_VAR}";
        var ex = Assert.Throws<InvalidOperationException>(() =>
            DependencyInjection.ResolveEnvironmentPlaceholders(raw, _ => null));

        Assert.Contains("MISSING_VAR", ex.Message);
    }
}
