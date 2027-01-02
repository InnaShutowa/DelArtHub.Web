using DelArtHub.Data;
using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.DanceStyles.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Clients.DanceStyles;

public sealed class DanceStyleService(DelArtHubDbContext dbContext) : IDanceStyleService
{
    public async Task<IReadOnlyList<DanceStyleTakingAwayDto>> GetDanceStylesTakingAwayAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.DanceStyles
                .Where(x => x.Groups.Any(q => !q.IsFinished))
                .AsNoTracking()
                .OrderBy(danceStyle => danceStyle.Id)
                .Select(danceStyle => new DanceStyleTakingAwayDto(danceStyle.Id,
                    danceStyle.Name,
                    danceStyle.TakingAwayDanceStyles
                        .Where(x => x.TakingAway != null)
                        .Select(x => new TakingAwayDto(
                            x.TakingAway!.Name,
                            x.TakingAway!.ExtraInfo
                        )).ToList()))
                .ToListAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }

    public async Task<DanceStyleDetailsDto?> GetDanceStylesDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.DanceStyles
                .Where(x => x.Id == id)
                .Where(x => x.Groups.Any(q => !q.IsFinished))
                .AsNoTracking()
                .OrderBy(danceStyle => danceStyle.Id)
                .Select(danceStyle => new DanceStyleDetailsDto(danceStyle.Id,
                    danceStyle.Name,
                    danceStyle.Description,
                    danceStyle.Shoes,
                    danceStyle.ShoesDescription,
                    danceStyle.ShortDescription,
                    danceStyle.IsOnHeels ?? false,
                    danceStyle.ChoreographerDanceStyles
                        .Where(x => x.User != null)
                        .Select(cd => new TeacherDto(cd.User!.Id, $"{cd.User.FirstName} {cd.User.LastName}"))
                        .ToList()))
                .SingleOrDefaultAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }

    public async Task<IReadOnlyList<DanceStyleDto>> GetDanceStylesListAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.DanceStyles
                .Where(x => x.Groups.Any(q => !q.IsFinished))
                .AsNoTracking()
                .OrderBy(danceStyle => danceStyle.Id)
                .Select(danceStyle => new DanceStyleDto(danceStyle.Id,
                    danceStyle.Name,
                    danceStyle.ShortDescription))
                .ToListAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }

    public async Task<IReadOnlyList<DropdownOption>> GetDanceStylesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.DanceStyles
                .AsNoTracking()
                .OrderBy(danceStyle => danceStyle.Id)
                .Select(danceStyle => new DropdownOption
                {
                    Value = danceStyle.Id,
                    Text = danceStyle.Name
                })
                .ToListAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }
}
