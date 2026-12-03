using CalendarService.Application.DTOs;
using CalendarService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalendarService.API.Controllers;

[ApiController]
[Route("api/v1/calendars")]
[Produces("application/json")]
public sealed class CalendarsController(ICalendarService calendarService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CalendarResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CalendarResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await calendarService.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(IReadOnlyList<CalendarResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CalendarResponseDto>>> GetActive(CancellationToken cancellationToken)
    {
        var result = await calendarService.GetActiveAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{calendarId}")]
    [ProducesResponseType(typeof(CalendarResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalendarResponseDto>> GetById(
        string calendarId,
        CancellationToken cancellationToken)
    {
        var result = await calendarService.GetByCalendarIdAsync(calendarId, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CalendarResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CalendarResponseDto>> Create(
        [FromBody] CreateCalendarRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await calendarService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { calendarId = created.CalendarId }, created);
    }

    [HttpPut("{calendarId}")]
    [ProducesResponseType(typeof(CalendarResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalendarResponseDto>> Update(
        string calendarId,
        [FromBody] UpdateCalendarRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await calendarService.UpdateAsync(calendarId, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPost("{calendarId}/inherit")]
    [ProducesResponseType(typeof(CalendarResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalendarResponseDto>> Inherit(
        string calendarId,
        [FromBody] InheritCalendarRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await calendarService.InheritAsync(calendarId, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{calendarId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string calendarId, CancellationToken cancellationToken)
    {
        await calendarService.DeleteAsync(calendarId, cancellationToken);
        return NoContent();
    }
}
