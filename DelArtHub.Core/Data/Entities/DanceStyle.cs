namespace DelArtHub.Core.Data.Entities;

public class DanceStyle
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<ChoreographerDanceStyle> ChoreographerDanceStyles { get; set; } = new List<ChoreographerDanceStyle>();
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
}
