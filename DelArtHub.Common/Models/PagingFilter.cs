namespace DelArtHub.Common.Models;

public abstract class PagingFilter
{
    public string? Search { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
