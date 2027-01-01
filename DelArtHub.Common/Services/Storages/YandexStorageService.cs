using Amazon.S3;
using Amazon.S3.Model;
using DelArtHub.Common.Interfaces;
using DelArtHub.Common.Models;
using Microsoft.Extensions.Options;

namespace DelArtHub.Common.Services.Storages;

public sealed class YandexStorageService(
    IAmazonS3 client,
    IOptions<YandexStorageOptions> options) : IFileStorageService
{
    public async Task UploadAsync(
        string objectKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);

        var request = new PutObjectRequest
        {
            BucketName = options.Value.BucketName,
            Key = objectKey,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
            UseChunkEncoding = false
        };

        await client.PutObjectAsync(request, cancellationToken);
    }
}
