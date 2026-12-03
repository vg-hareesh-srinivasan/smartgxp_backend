using System.Text.RegularExpressions;
using CalendarService.Application.Interfaces;
using CalendarService.Domain.Repositories;
using CalendarService.Infrastructure.Persistence;
using CalendarService.Infrastructure.Repositories;
using CalendarService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CalendarService.Infrastructure;

public static partial class DependencyInjection
{
    [GeneratedRegex(@"\$\{([A-Za-z_][A-Za-z0-9_]*)\}", RegexOptions.Compiled)]
    private static partial Regex EnvVarPlaceholderPattern();

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var rawConnectionString = configuration.GetConnectionString("CalendarDb");
        if (string.IsNullOrWhiteSpace(rawConnectionString))
        {
            throw new InvalidOperationException(
                "PostgreSQL connection string 'ConnectionStrings:CalendarDb' is not configured. " +
                "Provide it in appsettings.Secrets.json or .NET User Secrets.");
        }

        var connectionString = ResolveEnvironmentPlaceholders(rawConnectionString);

        services.AddDbContext<CalendarDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", CalendarDbContext.SchemaName)));

        services.AddScoped<ICalendarRepository, CalendarRepository>();
        services.AddSingleton<ICalendarIdGenerator, CalendarIdGenerator>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }

    public static string ResolveEnvironmentPlaceholders(
        string value,
        Func<string, string?>? envLookup = null)
    {
        var lookup = envLookup ?? GetEnvironmentVariableAnyScope;

        return EnvVarPlaceholderPattern().Replace(value, match =>
        {
            var varName = match.Groups[1].Value;
            var resolved = lookup(varName);
            if (string.IsNullOrWhiteSpace(resolved))
            {
                throw new InvalidOperationException(
                    $"Environment variable '{varName}' referenced in 'ConnectionStrings:CalendarDb' is not set.");
            }

            return resolved;
        });
    }

    private static string? GetEnvironmentVariableAnyScope(string name) =>
        Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Process)
        ?? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User)
        ?? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Machine);
}
