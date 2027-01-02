using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.Users;
using DelArtHub.Services.Clients.Users.Dtos;
using DelArtHub.Web.Controllers.Clients.Users.Requests;
using Microsoft.AspNetCore.Mvc;

namespace DelArtHub.Web.Controllers.Clients.Users;

[ApiController]
[Route("api/[controller]")]
public sealed class UserController(IUserService userService) : ControllerBase
{
    [HttpGet("details")]
    [ProducesResponseType(typeof(UserDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDetailsDto>> GetUserDetails(
        [FromQuery] long id,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetUserDetailsAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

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
