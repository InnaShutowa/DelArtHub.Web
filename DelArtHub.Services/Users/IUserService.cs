using DelArtHub.Services.Users.Dtos;
using DelArtHub.Services.Users.Filters;

namespace DelArtHub.Services.Users;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(
        UserFilter filter,
        CancellationToken cancellationToken = default);
}
