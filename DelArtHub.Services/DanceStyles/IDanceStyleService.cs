using DelArtHub.Core.Models;

namespace DelArtHub.Services.DanceStyles;

public interface IDanceStyleService
{
    Task<IReadOnlyList<DropdownOption>> GetDanceStylesAsync(
        CancellationToken cancellationToken = default);
}
