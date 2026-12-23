using DelArtHub.Services.Schedules.Filters;

namespace DelArtHub.Web.Controllers.Schedules.Requests;

public sealed class ScheduleRequest
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public long? ChoreographerId { get; init; }

    public ScheduleFilter ToFilter() => new()
    {
        StartDate = StartDate,
        EndDate = EndDate,
        ChoreographerId = ChoreographerId
    };
}
