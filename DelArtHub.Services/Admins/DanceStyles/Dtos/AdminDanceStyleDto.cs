namespace DelArtHub.Services.Admins.DanceStyles.Dtos;

public sealed record AdminDanceStyleDto(
    int Id,
    string Name,
    string? ShortName,
    string? ShortDescription);
