using DelArtHub.Data;
using DelArtHub.Common.Enums;
using DelArtHub.Services.Clients.Schedules.Dtos;
using DelArtHub.Services.Clients.Schedules.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Clients.Schedules;

public sealed class ScheduleService(DelArtHubDbContext dbContext) : IScheduleService
{
    public async Task<ScheduleDetailsDto?> GetScheduleDetailsAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.Trainings
                .AsNoTracking()
                .Where(training => training.Id == id)
                .Select(training => new ScheduleDetailsDto(
                    training.Group == null ? null : training.Group.Caption,
                    training.DanceStyleId,
                    training.ChoreographerId,
                    training.DanceStyle == null
                        ? Array.Empty<string>()
                        : training.DanceStyle.TakingAwayDanceStyles
                            .Select(takingAwayDanceStyle => takingAwayDanceStyle.TakingAway!.IfAvailable 
                                ? $"{takingAwayDanceStyle.TakingAway!.Name} (при наличии)"
                                : takingAwayDanceStyle.TakingAway!.Name)
                            .ToArray()))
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
                .Where(training => training.Group != null
                    && (!training.Group!.NextStartDate.HasValue
                        || training.Group!.NextStartDate <= filter.EndDate 
                            && (training.Group!.FinishDate == null 
                                || training.Group!.FinishDate >= filter.StartDate)));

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
                    training.Choreographer.FirstName ?? "",
                    training.DanceStyle == null ? "" : training.DanceStyle.Name ?? "",
                    training.DanceStyle == null ? "" : training.DanceStyle.ShortName ?? "",
                    (LevelTrainingEnum)(training.Group == null ? 1
                        : training.Group.LevelOfTraining == null ? 1
                            : training.Group.LevelOfTraining.Level ?? 1),
                    training.Group == null ? string.Empty
                        : training.Group.GroupType == null ? string.Empty 
                            : training.Group.GroupType.Code))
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
