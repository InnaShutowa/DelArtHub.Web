using System.Text.Json.Serialization;
using DelArtHub.Common.Enums;

namespace DelArtHub.Services.Admins.Media.Dtos;

public sealed record MediaAttachmentDto
{
    public required Guid Id { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter<MediaAttachmentEnum>))]
    public required MediaAttachmentEnum Type { get; init; }

    public int? Order { get; init; }
    public int? DanceStyleId { get; init; }
    public long? UserId { get; init; }
    public long? GroupId { get; init; }
}
