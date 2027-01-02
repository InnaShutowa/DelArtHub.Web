using DelArtHub.Data;
using DelArtHub.Services.Admins.DanceStyles.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Admins.DanceStyles;

public sealed class AdminDanceStyleService(DelArtHubDbContext dbContext) : IAdminDanceStyleService
{
    public async Task<IReadOnlyList<AdminDanceStyleDto>> GetDanceStylesListAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.DanceStyles
            .AsNoTracking()
            .OrderBy(danceStyle => danceStyle.Id)
            .Select(danceStyle => new AdminDanceStyleDto(
                danceStyle.Id,
                danceStyle.Name,
                danceStyle.ShortName,
                danceStyle.ShortDescription))
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminDanceStyleDetailsDto?> GetDanceStyleDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.DanceStyles
            .AsNoTracking()
            .Where(danceStyle => danceStyle.Id == id)
            .Select(danceStyle => new AdminDanceStyleDetailsDto(
                danceStyle.Id,
                danceStyle.Name,
                danceStyle.ShortName,
                danceStyle.Description,
                danceStyle.Shoes,
                danceStyle.ShoesDescription,
                danceStyle.ShortDescription,
                danceStyle.IsOnHeels,
                danceStyle.ChoreographerDanceStyles
                    .Where(x => x.User != null)
                    .Select(x => new TeacherDto(x.User!.Id, $"{x.User.FirstName} {x.User.LastName}"))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
