
namespace DelArtHub.Services.Clients.DanceStyles.Dtos
{
    public sealed record DanceStyleDetailsDto(int Id, 
        string Name, 
        string? Description, 
        string? Shoes, 
        string? ShoesDescription, 
        string? ShortDescription,
        bool IsOnHeels,
        IReadOnlyList<TeacherDto> Teachers);

    public sealed record TeacherDto(long Id, string Name);
}
