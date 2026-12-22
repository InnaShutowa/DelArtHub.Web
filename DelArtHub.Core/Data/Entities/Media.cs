namespace DelArtHub.Core.Data.Entities;

public class Media
{
    public long Id { get; set; }
    public string? Path { get; set; }
    public long? MediaTypeId { get; set; }
    public byte[]? Bytes { get; set; }
    public MediaType? MediaType { get; set; }
    public ICollection<GroupMedia> GroupMedias { get; set; } = new List<GroupMedia>();
}
