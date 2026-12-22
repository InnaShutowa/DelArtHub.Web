namespace DelArtHub.Core.Data.Entities;

public class Role
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string? Name { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}
