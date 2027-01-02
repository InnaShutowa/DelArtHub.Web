using DelArtHub.Services.Admins.DanceStyles;
using DelArtHub.Services.Admins.DanceStyles.Dtos;
using DelArtHub.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Admins.DanceStyles;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AdminIdentity.Policy)]
[EnableCors(AdminIdentity.Policy)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class AdminDanceStyleController(IAdminDanceStyleService danceStyleService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AdminDanceStyleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AdminDanceStyleDto>>> GetDanceStylesListAsync(
        CancellationToken cancellationToken)
    {
        var danceStyles = await danceStyleService.GetDanceStylesListAsync(cancellationToken);
        return Ok(danceStyles);
    }

    [HttpGet("details")]
    [ProducesResponseType(typeof(AdminDanceStyleDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminDanceStyleDetailsDto>> GetDanceStyleDetailsAsync(
        [FromQuery] int id,
        CancellationToken cancellationToken)
    {
        var danceStyle = await danceStyleService.GetDanceStyleDetailsAsync(id, cancellationToken);
        return danceStyle is null ? NotFound() : Ok(danceStyle);
    }
}
