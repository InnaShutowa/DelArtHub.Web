namespace DelArtHub.Common.Interfaces;

public interface IFileStorageService
{
    Task UploadAsync(
        string objectKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);
}
