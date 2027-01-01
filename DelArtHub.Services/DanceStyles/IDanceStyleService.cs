using DelArtHub.Common.Models;
using DelArtHub.Services.DanceStyles.Dtos;

namespace DelArtHub.Services.DanceStyles;

public interface IDanceStyleService
{
    Task<IReadOnlyList<DanceStyleTakingAwayDto>> GetDanceStylesTakingAwayAsync(
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DropdownOption>> GetDanceStylesAsync(
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DanceStyleDto>> GetDanceStylesListAsync(
        CancellationToken cancellationToken = default);
    Task<DanceStyleDetailsDto?> GetDanceStylesDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);
}
