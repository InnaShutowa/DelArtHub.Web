namespace DelArtHub.Core.Data.Entities;

public class NewMedia
{
    public long Id { get; set; }
    public long NewsId { get; set; }
    public string Filename { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string? MediaGroupId { get; set; }
    public long? Width { get; set; }
    public long? Height { get; set; }
    public News? News { get; set; }
}
