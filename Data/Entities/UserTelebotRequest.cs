namespace DelArtHub.Web.Data.Entities;

public class UserTelebotRequest
{
    public long Id { get; set; }
    public string UserTelegramBotId { get; set; } = string.Empty;
    public string LastRequest { get; set; } = string.Empty;
}
