using DelArtHub.Common.Enums;

namespace DelArtHub.Services.Clients.Schedules.Dtos;

public sealed record SheduleDto(
    long trainId,
    TimeSpan Time,
    WeekdaysEnum DayOfWeek,
    string ChoreographerName,
    string ChoreographerFirstName,
    string Name,
    string ShortName,
    LevelTrainingEnum levelTraining,
    string GroupType);
