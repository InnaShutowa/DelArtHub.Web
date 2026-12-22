namespace DelArtHub.Services.Users.Dtos;

public sealed record UserDto(
    long Id,
    string TelegramId,
    string? UserName,
    string? FirstName,
    string? LastName,
    long RoleId,
    string? Instagram,
    string? Telegram,
    DateOnly? CreatedAt,
    bool SendMess,
    string? TelegramChatId);
