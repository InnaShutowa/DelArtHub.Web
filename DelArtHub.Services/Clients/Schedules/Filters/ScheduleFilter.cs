namespace DelArtHub.Services.Clients.Schedules.Filters;

public sealed class ScheduleFilter
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public long[]? ChoreographerIds { get; init; }
    public long[]? DanceStyleIds { get; init; }
}
