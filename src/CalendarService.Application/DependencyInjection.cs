using CalendarService.Application.Interfaces;
using CalendarService.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CalendarService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICalendarService, CalendarApplicationService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        return services;
    }
}
