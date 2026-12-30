namespace DelArtHub.Core.Data.Entities;

public class TakingAway
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? ExtraInfo { get; set; }
    public bool IfAvailable { get; set; } = false;
    public ICollection<TakingAwayDanceStyle> TakingAwayDanceStyles { get; set; } = new List<TakingAwayDanceStyle>();
}
