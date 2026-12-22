namespace DelArtHub.Core.Data.Entities;

public class LevelOfTraining
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public long? Level { get; set; }
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}
