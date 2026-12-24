namespace DelArtHub.Core.Data.Entities;

public class TakingAwayDanceStyle
{
    public int TakingAwayId { get; set; }
    public int DanceStyleId { get; set; }
    public TakingAway? TakingAway { get; set; }
    public DanceStyle? DanceStyle { get; set; }
}
