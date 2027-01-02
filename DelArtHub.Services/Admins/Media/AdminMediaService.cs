using DelArtHub.Common.Interfaces;
using DelArtHub.Data;
using DelArtHub.Data.Entities;
using DelArtHub.Services.Admins.Media.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Admins.Media;

public sealed class AdminMediaService(
    DelArtHubDbContext dbContext,
    IFileStorageService fileStorageService) : IAdminMediaService
{
    public async Task<Guid> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        long size,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid();
        var mediaFile = new MediaFile
        {
            Id = id,
            FileName = fileName,
            ObjectKey = $"media/{id:N}{Path.GetExtension(fileName)}",
            ContentType = contentType,
            Size = size,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        dbContext.MediaFiles.Add(mediaFile);
        await dbContext.SaveChangesAsync(cancellationToken);

        await fileStorageService.UploadAsync(mediaFile.ObjectKey, content, contentType, cancellationToken);
        await transaction.CommitAsync(CancellationToken.None);
        return id;
    }

    public async Task<bool> AttachAsync(
        IReadOnlyList<MediaAttachmentDto> attachments,
        CancellationToken cancellationToken = default)
    {
        var fileIds = attachments.Select(x => x.Id).Distinct().ToArray();
        var danceStyleIds = attachments.Where(x => x.DanceStyleId.HasValue)
            .Select(x => x.DanceStyleId!.Value).Distinct().ToArray();
        var userIds = attachments.Where(x => x.UserId.HasValue)
            .Select(x => x.UserId!.Value).Distinct().ToArray();
        var groupIds = attachments.Where(x => x.GroupId.HasValue)
            .Select(x => x.GroupId!.Value).Distinct().ToArray();

        if (await dbContext.MediaFiles.AsNoTracking()
                .CountAsync(x => fileIds.Contains(x.Id) && !x.IsDeleted, cancellationToken) != fileIds.Length
            || (danceStyleIds.Length > 0 && await dbContext.DanceStyles.AsNoTracking()
                .CountAsync(x => danceStyleIds.Contains(x.Id), cancellationToken) != danceStyleIds.Length)
            || (userIds.Length > 0 && await dbContext.Users.AsNoTracking()
                .CountAsync(x => userIds.Contains(x.Id), cancellationToken) != userIds.Length)
            || (groupIds.Length > 0 && await dbContext.Groups.AsNoTracking()
                .CountAsync(x => groupIds.Contains(x.Id), cancellationToken) != groupIds.Length))
        {
            return false;
        }

        dbContext.MediaAttachments.AddRange(attachments.Select(item => new MediaAttachment
        {
            MediaFileId = item.Id,
            Type = item.Type,
            Order = item.Order,
            DanceStyleId = item.DanceStyleId,
            UserId = item.UserId,
            GroupId = item.GroupId
        }));
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
