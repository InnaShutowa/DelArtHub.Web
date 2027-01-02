using DelArtHub.Services.Admins.DanceStyles.Dtos;

namespace DelArtHub.Services.Admins.DanceStyles;

public interface IAdminDanceStyleService
{
    Task<IReadOnlyList<AdminDanceStyleDto>> GetDanceStylesListAsync(
        CancellationToken cancellationToken = default);

    Task<AdminDanceStyleDetailsDto?> GetDanceStyleDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);
}
