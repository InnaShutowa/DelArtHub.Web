namespace DelArtHub.Services.Clients.Users.Dtos;

public sealed record UserDetailsDto(
    long Id,
    string Name,
    string? FullInfo,
    string? Achievements,
    IReadOnlyList<UserDanceStyleDto> DanceStyles,
    IReadOnlyList<UserGroupDto> Trainings);

public sealed record UserDanceStyleDto(int Id, string Name);

public sealed record UserGroupDto(long Id, string? Trains, int DanceStyleId, string DanceStyleName);
