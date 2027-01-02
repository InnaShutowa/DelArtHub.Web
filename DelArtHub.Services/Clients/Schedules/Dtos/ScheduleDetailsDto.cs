namespace DelArtHub.Services.Clients.Schedules.Dtos;

public sealed record ScheduleDetailsDto(
    string? Caption,
    int? DanceStyleId,
    long ChoreographerId,
    string[] TakingAwayNames);
