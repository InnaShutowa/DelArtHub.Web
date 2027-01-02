namespace DelArtHub.Services.Admins.DanceStyles.Dtos;

public sealed record AdminDanceStyleDetailsDto(
    int Id,
    string Name,
    string? ShortName,
    string? Description,
    string? Shoes,
    string? ShoesDescription,
    string? ShortDescription,
    bool? IsOnHeels,
    IReadOnlyList<TeacherDto> Teachers);

public sealed record TeacherDto(long Id, string Name);
