namespace DelArtHub.Core.Data.Entities;

public class News
{
    public long Id { get; set; }
    public string? Caption { get; set; }
    public long? UserId { get; set; }
    public string? MediaGroupId { get; set; }
    public bool? IsSending { get; set; }
    public User? User { get; set; }
    public ICollection<NewMedia> NewMedia { get; set; } = new List<NewMedia>();
}
