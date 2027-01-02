using DelArtHub.Data;
using DelArtHub.Services.Clients.LevelOfTrainings.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Clients.LevelOfTrainings;

public sealed class LevelOfTrainingService(DelArtHubDbContext dbContext) : ILevelOfTrainingService
{
    public async Task<IReadOnlyList<LevelOfTrainingDto>> GetLevelsOfTrainingAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.LevelsOfTraining
                .AsNoTracking()
                .Select(level => new LevelOfTrainingDto(level.Id, level.Name))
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
