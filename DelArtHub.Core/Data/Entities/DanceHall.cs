namespace DelArtHub.Core.Data.Entities;

public class DanceHall
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
}
