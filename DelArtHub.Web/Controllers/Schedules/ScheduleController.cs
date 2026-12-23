using DelArtHub.Services.Schedules;
using DelArtHub.Services.Schedules.Dtos;
using DelArtHub.Web.Controllers.Schedules.Requests;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Schedules;

[ApiController]
[Route("api/[controller]")]
public sealed class ScheduleController(IScheduleService scheduleService) : ControllerBase
{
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
