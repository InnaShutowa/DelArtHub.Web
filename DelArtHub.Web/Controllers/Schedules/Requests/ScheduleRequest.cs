using DelArtHub.Services.Schedules.Filters;

namespace DelArtHub.Web.Controllers.Schedules.Requests;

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
