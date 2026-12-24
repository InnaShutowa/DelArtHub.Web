namespace DelArtHub.Core.Data.Entities;

public class User
{
    public long Id { get; set; }
    public string TelegramId { get; set; } = null!;
    public string? UserName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public long RoleId { get; set; }
    public string? Instagram { get; set; }
    public string? Telegram { get; set; }
    public DateOnly? CreatedAt { get; set; }
    public bool SendMess { get; set; }
    public string? TelegramChatId { get; set; }
    public Role? Role { get; set; }
    public string? ShortInfo { get; set; }
    public string? FullInfo { get; set; }
    public string? Achievements { get; set; }
    public ICollection<ChoreographerDanceStyle> ChoreographerDanceStyles { get; set; } = new List<ChoreographerDanceStyle>();
    public ICollection<Group> ChoreographedGroups { get; set; } = new List<Group>();
    public ICollection<Training> ChoreographedTrainings { get; set; } = new List<Training>();
    public ICollection<News> News { get; set; } = new List<News>();
}
