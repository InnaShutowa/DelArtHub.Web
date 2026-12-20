namespace DelArtHub.Web.Data.Entities;

public class ChoreographerDanceStyle
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public int? DanceStyleId { get; set; }
    public User? User { get; set; }
    public DanceStyle? DanceStyle { get; set; }
}
