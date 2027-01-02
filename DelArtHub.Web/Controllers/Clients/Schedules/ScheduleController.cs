using DelArtHub.Services.Clients.Schedules;
using DelArtHub.Services.Clients.Schedules.Dtos;
using DelArtHub.Web.Controllers.Clients.Schedules.Requests;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.Schedules;

[ApiController]
[Route("api/[controller]")]
public sealed class ScheduleController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet("details")]
    [ProducesResponseType(typeof(ScheduleDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ScheduleDetailsDto>> GetScheduleDetails(
        [FromQuery] long id,
        CancellationToken cancellationToken)
    {
        var details = await scheduleService.GetScheduleDetailsAsync(id, cancellationToken);
        return details is null ? NotFound() : Ok(details);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SheduleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SheduleDto>>> GetSchedule(
        [FromQuery] ScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var schedule = await scheduleService.GetScheduleAsync(request.ToFilter(), cancellationToken);
        return Ok(schedule);
    }
}
