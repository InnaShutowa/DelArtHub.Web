using DelArtHub.Core.Data;
using DelArtHub.Core.Enums;
using DelArtHub.Services.Schedules.Dtos;
using DelArtHub.Services.Schedules.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Schedules;

public sealed class ScheduleService(DelArtHubDbContext dbContext) : IScheduleService
{
    public async Task<IReadOnlyList<SheduleDto>> GetScheduleAsync(
        ScheduleFilter filter,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(filter);

            if (filter.EndDate < filter.StartDate)
            {
                throw new ArgumentException("EndDate must be on or after StartDate.", nameof(filter));
            }

            var query = dbContext.Trainings
                .AsNoTracking()
                .Where(training => !training.DateAndTime.HasValue
                            || training.DateAndTime.HasValue &&
                                   training.DateAndTime.Value >= filter.StartDate &&
                                   training.DateAndTime.Value <= filter.EndDate);

            if (filter.ChoreographerIds is { Length: > 0 })
            {
                query = query.Where(training => filter.ChoreographerIds.Contains(training.ChoreographerId));
            }

            if (filter.DanceStyleIds is { Length: > 0 })
            {
                query = query.Where(training => training.DanceStyleId.HasValue &&
                    filter.DanceStyleIds.Contains((long)training.DanceStyleId.Value));
            }

            return await query
                .OrderBy(training => training.DayOfWeek)
                .ThenBy(training => training.DanceStyleId)
                .ThenBy(training => training.Time)
                .Select(training => new SheduleDto(
                    training.Id,
                    training.Time.HasValue ? training.Time.Value.ToTimeSpan() : TimeSpan.Zero,
                    (WeekdaysEnum)(training.DayOfWeek ?? 1),
                    ((training.Choreographer.FirstName ?? "") + " " + (training.Choreographer.LastName ?? "")).Trim(),
                    training.DanceStyle == null ? "" : training.DanceStyle.Name ?? "",
                    (LevelTrainingEnum)(training.Group == null ? 1
                        : training.Group.LevelOfTraining == null ? 1
                            : training.Group.LevelOfTraining.Level ?? 1)))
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
