using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.Users.Dtos;
using DelArtHub.Services.Clients.Users.Filters;

namespace DelArtHub.Services.Clients.Users;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(
        UserFilter filter,
        CancellationToken cancellationToken = default);

    Task<UserDetailsDto?> GetUserDetailsAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DropdownOption>> GetChoreographersAsync(
        int[]? danceStyleIds = null,
        CancellationToken cancellationToken = default);
}
