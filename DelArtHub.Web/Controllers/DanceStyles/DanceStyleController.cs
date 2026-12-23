using DelArtHub.Core.Models;
using DelArtHub.Services.DanceStyles;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.DanceStyles;

[ApiController]
[Route("api/[controller]")]
public sealed class DanceStyleController(IDanceStyleService danceStyleService) : ControllerBase
{
    [HttpGet("dropdown")]
    [ProducesResponseType(typeof(IReadOnlyList<DropdownOption>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DropdownOption>>> GetDanceStyles(
        CancellationToken cancellationToken)
    {
        var danceStyles = await danceStyleService.GetDanceStylesAsync(cancellationToken);
        return Ok(danceStyles);
    }
}
