using DelArtHub.Services.Schedules.Dtos;
using DelArtHub.Services.Schedules.Filters;

namespace DelArtHub.Services.Schedules;

public interface IScheduleService
{
    Task<IReadOnlyList<SheduleDto>> GetScheduleAsync(
        ScheduleFilter filter,
        CancellationToken cancellationToken = default);
}
