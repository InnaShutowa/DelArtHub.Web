using DelArtHub.Services.Admins.Media.Dtos;

namespace DelArtHub.Services.Admins.Media;

public interface IAdminMediaService
{
    Task<Guid> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        long size,
        CancellationToken cancellationToken = default);

    Task<bool> AttachAsync(
        IReadOnlyList<MediaAttachmentDto> attachments,
        CancellationToken cancellationToken = default);
}
