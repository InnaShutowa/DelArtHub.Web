using DelArtHub.Core.Models;
using DelArtHub.Services.Users;
using DelArtHub.Services.Users.Dtos;
using DelArtHub.Web.Controllers.Users.Requests;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
public sealed class UserController(IUserService userService) : ControllerBase
{
    [HttpGet("choreographers/dropdown")]
    [ProducesResponseType(typeof(IReadOnlyList<DropdownOption>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DropdownOption>>> GetChoreographers(
        [FromQuery] int[]? danceStyleIds,
        CancellationToken cancellationToken)
    {
        var choreographers = await userService.GetChoreographersAsync(danceStyleIds, cancellationToken);
        return Ok(choreographers);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UserDto>>> GetUsers(
        [FromQuery] UserRequest request,
        CancellationToken cancellationToken)
    {
        var users = await userService.GetUsersAsync(request.ToFilter(), cancellationToken);
        return Ok(users);
    }
}
