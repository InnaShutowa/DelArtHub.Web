namespace DelArtHub.Services.Schedules.Filters;

public sealed class ScheduleFilter
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public long? ChoreographerId { get; init; }
}
