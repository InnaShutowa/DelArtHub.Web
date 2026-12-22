namespace DelArtHub.Core.Data.Entities;

public class Training
{
    public long Id { get; set; }
    public long? GroupId { get; set; }
    public TimeOnly? Time { get; set; }
    public long? DayOfWeek { get; set; }
    public long ChoreographerId { get; set; }
    public int? DanceStyleId { get; set; }
    public DateOnly? DateAndTime { get; set; }
    public long? DanceHallId { get; set; }
    public Group? Group { get; set; }
    public User Choreographer { get; set; } = null!;
    public DanceStyle? DanceStyle { get; set; }
    public DanceHall? DanceHall { get; set; }
}
