
namespace DelArtHub.Services.Clients.DanceStyles.Dtos
{
    public sealed record DanceStyleTakingAwayDto(int Id,
        string StyleName,
        IReadOnlyList<TakingAwayDto> TakingAways);
    public sealed record TakingAwayDto(string Name, string? ExtraInfo);
}
