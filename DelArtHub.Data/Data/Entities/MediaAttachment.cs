using DelArtHub.Common.Enums;

namespace DelArtHub.Data.Entities
{
    public class MediaAttachment
    {
        public long Id { get; set; }
        public Guid MediaFileId { get; set; }
        public int? DanceStyleId { get; set; }
        public long? UserId { get; set; }
        public long? GroupId { get; set; }
        public MediaAttachmentEnum Type { get; set; }
        public int? Order { get; set; }
        public MediaFile? MediaFile { get; set; }
        public DanceStyle? DanceStyle { get; set; }
        public User? User { get; set; }
        public Group? Group { get; set; }
    }
}
