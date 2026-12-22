namespace DelArtHub.Core.Data.Entities;

public class Group
{
    public long Id { get; set; }
    public long ChoreographerId { get; set; }
    public long DanceHallId { get; set; }
    public int DanceStyleId { get; set; }
    public string? Name { get; set; }
    public DateOnly? NextStartDate { get; set; }
    public bool RecruitmentIsUnderway { get; set; }
    public long? LevelOfTrainingId { get; set; }
    public string? Trains { get; set; }
    public long? GroupTypeId { get; set; }
    public DateOnly? FinishDate { get; set; }
    public bool IsFinished { get; set; }
    public string? Caption { get; set; }
    public User Choreographer { get; set; } = null!;
    public DanceHall DanceHall { get; set; } = null!;
    public DanceStyle DanceStyle { get; set; } = null!;
    public LevelOfTraining? LevelOfTraining { get; set; }
    public GroupType? GroupType { get; set; }
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
    public ICollection<GroupMedia> GroupMedias { get; set; } = new List<GroupMedia>();
}
