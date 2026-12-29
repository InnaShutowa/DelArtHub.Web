namespace DelArtHub.Core.Data.Entities;

public class DanceStyle
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? ShortName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Shoes { get; set; }
    public string? ShoesDescription { get; set; }
    public bool? IsOnHeels { get; set; }
    public ICollection<ChoreographerDanceStyle> ChoreographerDanceStyles { get; set; } = new List<ChoreographerDanceStyle>();
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
    public ICollection<TakingAwayDanceStyle> TakingAwayDanceStyles { get; set; } = new List<TakingAwayDanceStyle>();
}
