using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.DanceStyles;
using DelArtHub.Services.Clients.DanceStyles.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.DanceStyles;

[ApiController]
[Route("api/[controller]")]
public sealed class DanceStyleController(IDanceStyleService danceStyleService) : ControllerBase
{
    [HttpGet("takingAway")]
    [ProducesResponseType(typeof(IReadOnlyList<DanceStyleTakingAwayDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<DanceStyleTakingAwayDto>>> GetDanceStyleTakingAwayAsync(
        CancellationToken cancellationToken)
    {
        var danceStyle = await danceStyleService.GetDanceStylesTakingAwayAsync(cancellationToken);
        return danceStyle is null ? NotFound() : Ok(danceStyle);
    }

    [HttpGet("details")]
    [ProducesResponseType(typeof(DanceStyleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DanceStyleDto>> GetDanceStyleDetailAsync(
        [FromQuery] int id,
        CancellationToken cancellationToken)
    {
        var danceStyle = await danceStyleService.GetDanceStylesDetailsAsync(id, cancellationToken);
        return danceStyle is null ? NotFound() : Ok(danceStyle);
    }

    [HttpGet("dropdown")]
    [ProducesResponseType(typeof(IReadOnlyList<DropdownOption>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DropdownOption>>> GetDanceStyles(
    CancellationToken cancellationToken)
    {
        var danceStyles = await danceStyleService.GetDanceStylesAsync(cancellationToken);
        return Ok(danceStyles);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DanceStyleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DanceStyleDto>>> GetDanceStylesList(
    CancellationToken cancellationToken)
    {
        var danceStyles = await danceStyleService.GetDanceStylesListAsync(cancellationToken);
        return Ok(danceStyles);
    }
}
