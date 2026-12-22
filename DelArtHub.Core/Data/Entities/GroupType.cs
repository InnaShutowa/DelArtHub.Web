namespace DelArtHub.Core.Data.Entities;

public class GroupType
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}
