# Smart GxP Calendar — Full-Stack Setup & Migration Guide

## Architecture Overview
- **Backend (`backend/`)**: `.NET 10` (`net10.0`) DDD microservice (`SmartGxp.Calendar.sln`)
  - `CalendarService.Domain` — `Calendar` aggregate root, `CalendarHoliday`, enums, domain exceptions, `ICalendarRepository`.
  - `CalendarService.Application` — DTOs, `FluentValidation` validators, `ICalendarService` / `CalendarApplicationService`.
  - `CalendarService.Infrastructure` — EF Core + Npgsql (`CalendarDbContext` targeting `scheduler_manager.calendar` & `scheduler_manager.calendar_holiday`), `CalendarRepository`, IST timestamp & `CAL-YYYY-NNNN.001` ID generator.
  - `CalendarService.API` — `CalendarsController` (`api/v1/calendars`), RFC 7807 `ProblemDetails` global exception middleware, Swagger/OpenAPI, CORS, `/health` PostgreSQL check.
- **Frontend (`src/`)**: React + TypeScript + Vite calling `src/api/calendarApi.ts` via `src/hooks/useCalendars.ts`.

---

## 1. Configure PostgreSQL & Secrets
Ensure PostgreSQL is running on `localhost:5433` with database `sgp-local` and schema `scheduler_manager` (see `backend/database/schema.sql` for table DDL if initializing a fresh database).

Create `backend/src/CalendarService.API/appsettings.Secrets.json` (git-ignored) from the template and reference your database password via an environment variable (`${CALENDAR_DB_PASSWORD}`) so no plaintext password is stored in the file:
```json
{
  "ConnectionStrings": {
    "CalendarDb": "Host=localhost;Port=5433;Database=sgp-local;Username=YOUR_DB_USER;Password=${CALENDAR_DB_PASSWORD}"
  }
}
```
Set the `CALENDAR_DB_PASSWORD` environment variable in PowerShell before running the API:
```powershell
# Current terminal session:
$env:CALENDAR_DB_PASSWORD = "your_postgres_password"

# Or persist for your Windows user account:
[System.Environment]::SetEnvironmentVariable("CALENDAR_DB_PASSWORD", "your_postgres_password", "User")
```
Alternatively, use .NET User Secrets from `backend/src/CalendarService.API`:
```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:CalendarDb" "Host=localhost;Port=5433;Database=sgp-local;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

---

## 2. Run the .NET 10 Backend API
```powershell
cd backend
dotnet build
dotnet test
dotnet run --project src/CalendarService.API
```
- API base URL: `http://localhost:5032` (HTTPS: `https://localhost:7066`)
- Swagger UI (Development): `http://localhost:5032/swagger`
- Health Check: `http://localhost:5032/health`

---

## 3. Run the React Frontend
Ensure `.env` (or `.env.local`) at the repository root has:
```env
VITE_API_BASE_URL=http://localhost:5032
```
Then run:
```powershell
npm install
npm run dev
```
The Vite dev server runs at `http://localhost:5173`.
