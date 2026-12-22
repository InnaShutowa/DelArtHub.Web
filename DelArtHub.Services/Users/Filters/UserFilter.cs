using DelArtHub.Core.Models;

namespace DelArtHub.Services.Users.Filters;

public sealed class UserFilter : PagingFilter
{
    public long? RoleId { get; init; }}
