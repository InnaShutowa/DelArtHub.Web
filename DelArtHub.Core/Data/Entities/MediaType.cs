namespace DelArtHub.Core.Data.Entities;

public class MediaType
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public ICollection<Media> Medias { get; set; } = new List<Media>();
}
