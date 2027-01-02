using DelArtHub.Services.Clients.Schedules.Filters;

namespace DelArtHub.Web.Controllers.Clients.Schedules.Requests;

public sealed class ScheduleRequest
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public long[]? ChoreographerIds { get; init; }
    public long[]? DanceStyleIds { get; init; }

    public ScheduleFilter ToFilter() => new()
    {
        StartDate = StartDate,
        EndDate = EndDate,
        ChoreographerIds = ChoreographerIds,
        DanceStyleIds = DanceStyleIds
    };
}
