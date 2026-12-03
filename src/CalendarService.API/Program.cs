using System.Text.Json;
using CalendarService.API.Middleware;
using CalendarService.Application;
using CalendarService.Application.Options;
using CalendarService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);

builder.Services.Configure<CalendarDefaultsOptions>(
    builder.Configuration.GetSection(CalendarDefaultsOptions.SectionName));

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var rawConnectionString = builder.Configuration.GetConnectionString("CalendarDb");
var healthChecks = builder.Services.AddHealthChecks();
if (!string.IsNullOrWhiteSpace(rawConnectionString))
{
    var resolvedConnectionString = CalendarService.Infrastructure.DependencyInjection.ResolveEnvironmentPlaceholders(rawConnectionString);
    healthChecks.AddNpgSql(resolvedConnectionString, name: "postgresql");
}

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendCors");
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program;
