using DelArtHub.Services.Clients.Schedules.Dtos;
using DelArtHub.Services.Clients.Schedules.Filters;

namespace DelArtHub.Services.Clients.Schedules;

public interface IScheduleService
{
    Task<IReadOnlyList<SheduleDto>> GetScheduleAsync(
        ScheduleFilter filter,
        CancellationToken cancellationToken = default);

    Task<ScheduleDetailsDto?> GetScheduleDetailsAsync(
        long id,
        CancellationToken cancellationToken = default);
}
