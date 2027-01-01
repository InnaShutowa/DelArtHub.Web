
namespace DelArtHub.Data.Entities
{
    public class MediaFile
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = null!;
        public string ObjectKey { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long Size { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Для фото - можно тут хранить связанную png прозрачную превьюшку, чтобы не генерировать каждый раз на лету
        /// </summary>
        public string? PreviewObjectKey { get; set; }
        public ICollection<MediaAttachment> Attachments { get; set; } = new List<MediaAttachment>();
    }
}
