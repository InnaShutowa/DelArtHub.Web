using DelArtHub.Core.Models;
using DelArtHub.Services.Users.Filters;

namespace DelArtHub.Web.Controllers.Users.Requests;

public sealed class UserRequest : PagingFilter
{
    public long? RoleId { get; init; }

    public UserFilter ToFilter() => new()
    {
        Search = Search,
        Page = Page,
        PageSize = PageSize,
        RoleId = RoleId
    };
}
