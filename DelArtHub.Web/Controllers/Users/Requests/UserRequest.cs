using DelArtHub.Common.Models;
using DelArtHub.Services.Users.Filters;

namespace DelArtHub.Web.Controllers.Users.Requests;

public sealed class UserRequest : PagingFilter
{
    public UserFilter ToFilter() => new()
    {
        Search = Search,
        Page = Page,
        PageSize = PageSize
    };
}
