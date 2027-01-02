namespace DelArtHub.Services.Clients.Users.Dtos;

public sealed record UserDto(
    long Id,
    string? FirstName,
    string? Instagram,
    string? Telegram,
    string? ShortInfo);
