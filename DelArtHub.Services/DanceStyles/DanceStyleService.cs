using DelArtHub.Core.Data;
using DelArtHub.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.DanceStyles;

public sealed class DanceStyleService(DelArtHubDbContext dbContext) : IDanceStyleService
{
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
