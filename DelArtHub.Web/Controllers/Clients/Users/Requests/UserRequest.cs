using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.Users.Filters;

namespace DelArtHub.Web.Controllers.Clients.Users.Requests;

public sealed class UserRequest : PagingFilter
{
    public UserFilter ToFilter() => new()
    {
        Search = Search,
        Page = Page,
        PageSize = PageSize
    };
}
