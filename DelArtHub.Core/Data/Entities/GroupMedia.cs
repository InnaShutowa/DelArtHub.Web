namespace DelArtHub.Core.Data.Entities;

public class GroupMedia
{
    public long Id { get; set; }
    public long GroupId { get; set; }
    public long MediaId { get; set; }
    public Group? Group { get; set; }
    public Media? Media { get; set; }
}
