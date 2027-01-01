using DelArtHub.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Data;

public class DelArtHubDbContext(DbContextOptions<DelArtHubDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ChoreographerDanceStyle> ChoreographerDanceStyles => Set<ChoreographerDanceStyle>();
    public DbSet<DanceStyle> DanceStyles => Set<DanceStyle>();
    public DbSet<TakingAway> TakingAways => Set<TakingAway>();
    public DbSet<TakingAwayDanceStyle> TakingAwayDanceStyles => Set<TakingAwayDanceStyle>();
    public DbSet<DanceHall> DanceHalls => Set<DanceHall>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupType> GroupTypes => Set<GroupType>();
    public DbSet<LevelOfTraining> LevelsOfTraining => Set<LevelOfTraining>();
    public DbSet<Training> Trainings => Set<Training>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<Media> Medias => Set<Media>();
    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
    public DbSet<MediaAttachment> MediaAttachments => Set<MediaAttachment>();
    public DbSet<MediaType> MediaTypes => Set<MediaType>();
    public DbSet<GroupMedia> GroupMedias => Set<GroupMedia>();
    public DbSet<News> News => Set<News>();
    public DbSet<NewMedia> NewMedias => Set<NewMedia>();
    public DbSet<UserTelebotRequest> UserTelebotRequests => Set<UserTelebotRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.TelegramId).HasColumnName("telegramId").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.UserName).HasColumnName("userName").HasColumnType("character varying");
            entity.Property(x => x.FirstName).HasColumnName("firstName").HasColumnType("character varying");
            entity.Property(x => x.LastName).HasColumnName("lastName").HasColumnType("character varying");
            entity.Property(x => x.RoleId).HasColumnName("roleId").HasColumnType("bigint");
            entity.Property(x => x.Instagram).HasColumnName("instagram").HasColumnType("character varying");
            entity.Property(x => x.Telegram).HasColumnName("telegram").HasColumnType("character varying");
            entity.Property(x => x.CreatedAt).HasColumnName("createdAt").HasColumnType("date");
            entity.Property(x => x.SendMess).HasColumnName("sendMess").HasColumnType("boolean");
            entity.Property(x => x.ShortInfo).HasColumnName("shortInfo").HasColumnType("character varying");
            entity.Property(x => x.FullInfo).HasColumnName("fullInfo").HasColumnType("character varying");
            entity.Property(x => x.Achievements).HasColumnName("achievements").HasColumnType("character varying");
            entity.Property(x => x.TelegramChatId).HasColumnName("telegramChatId").HasColumnType("character varying");
            entity.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Code).HasColumnName("code").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying");
        });

        modelBuilder.Entity<ChoreographerDanceStyle>(entity =>
        {
            entity.ToTable("choreographerDanceStyles", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.UserId).HasColumnName("userId").HasColumnType("bigint");
            entity.Property(x => x.DanceStyleId).HasColumnName("danceStyleId").HasColumnType("integer");
            entity.HasOne(x => x.User).WithMany(x => x.ChoreographerDanceStyles).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceStyle).WithMany(x => x.ChoreographerDanceStyles).HasForeignKey(x => x.DanceStyleId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<DanceStyle>(entity =>
        {
            entity.ToTable("danceStyles", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("integer");
            entity.Property(x => x.Name).HasColumnName("Name").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.ShortName).HasColumnName("ShortName").HasColumnType("character varying");
            entity.Property(x => x.Description).HasColumnName("Description").HasColumnType("character varying");
            entity.Property(x => x.Shoes).HasColumnName("Shoes").HasColumnType("character varying");
            entity.Property(x => x.ShoesDescription).HasColumnName("ShoesDescription").HasColumnType("character varying");
            entity.Property(x => x.ShortDescription).HasColumnName("ShortDescription").HasColumnType("character varying");
            entity.Property(x => x.IsOnHeels).HasColumnName("IsOnHeels").HasColumnType("boolean");
        });

        modelBuilder.Entity<TakingAway>(entity =>
        {
            entity.ToTable("takingAway", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("integer"); 
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.ExtraInfo).HasColumnName("ExtraInfo").HasColumnType("character varying");
            entity.Property(x => x.IfAvailable).HasColumnName("IfAvailable").HasColumnType("boolean");
        });

        modelBuilder.Entity<TakingAwayDanceStyle>(entity =>
        {
            entity.ToTable("takingAwayDanceStyles", "public");
            entity.HasKey(x => new { x.TakingAwayId, x.DanceStyleId });
            entity.Property(x => x.TakingAwayId).HasColumnName("takingAwayId").HasColumnType("integer");
            entity.Property(x => x.DanceStyleId).HasColumnName("danceStyleId").HasColumnType("integer");
            entity.HasOne(x => x.TakingAway)
                .WithMany(x => x.TakingAwayDanceStyles)
                .HasForeignKey(x => x.TakingAwayId)
                .OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceStyle)
                .WithMany(x => x.TakingAwayDanceStyles)
                .HasForeignKey(x => x.DanceStyleId)
                .OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<DanceHall>(entity =>
        {
            entity.ToTable("danceHalls", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Name).HasColumnName("Name").HasColumnType("character varying");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("groups", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.ChoreographerId).HasColumnName("choreographerId").HasColumnType("bigint");
            entity.Property(x => x.DanceHallId).HasColumnName("danceHallId").HasColumnType("bigint");
            entity.Property(x => x.DanceStyleId).HasColumnName("danceStyleId").HasColumnType("integer");
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying");
            entity.Property(x => x.NextStartDate).HasColumnName("nextStartDate").HasColumnType("date");
            entity.Property(x => x.RecruitmentIsUnderway).HasColumnName("recruitmentIsUnderway").HasColumnType("boolean");
            entity.Property(x => x.LevelOfTrainingId).HasColumnName("levelOfTrainingId").HasColumnType("bigint");
            entity.Property(x => x.Trains).HasColumnName("trains").HasColumnType("character varying");
            entity.Property(x => x.GroupTypeId).HasColumnName("groupTypeId").HasColumnType("bigint");
            entity.Property(x => x.FinishDate).HasColumnName("finishDate").HasColumnType("date");
            entity.Property(x => x.IsFinished).HasColumnName("isFinished").HasColumnType("boolean");
            entity.Property(x => x.Caption).HasColumnName("caption").HasColumnType("character varying");
            entity.HasOne(x => x.Choreographer).WithMany(x => x.ChoreographedGroups).HasForeignKey(x => x.ChoreographerId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceHall).WithMany(x => x.Groups).HasForeignKey(x => x.DanceHallId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceStyle).WithMany(x => x.Groups).HasForeignKey(x => x.DanceStyleId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.LevelOfTraining).WithMany(x => x.Groups).HasForeignKey(x => x.LevelOfTrainingId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.GroupType).WithMany(x => x.Groups).HasForeignKey(x => x.GroupTypeId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<GroupType>(entity =>
        {
            entity.ToTable("groupType", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Code).HasColumnName("code").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying").IsRequired();
        });

        modelBuilder.Entity<LevelOfTraining>(entity =>
        {
            entity.ToTable("levelOfTraining", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying");
            entity.Property(x => x.Level).HasColumnName("level").HasColumnType("bigint");
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.ToTable("trainings", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.GroupId).HasColumnName("groupId").HasColumnType("bigint");
            entity.Property(x => x.Time).HasColumnName("time").HasColumnType("time without time zone");
            entity.Property(x => x.DayOfWeek).HasColumnName("dayOfWeek").HasColumnType("bigint");
            entity.Property(x => x.ChoreographerId).HasColumnName("choreographerId").HasColumnType("bigint");
            entity.Property(x => x.DanceStyleId).HasColumnName("danceStyleId").HasColumnType("integer");
            entity.Property(x => x.DateAndTime).HasColumnName("dateAndTime").HasColumnType("date");
            entity.Property(x => x.DanceHallId).HasColumnName("danceHallId").HasColumnType("bigint");
            entity.HasOne(x => x.Group).WithMany(x => x.Trainings).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.Choreographer).WithMany(x => x.ChoreographedTrainings).HasForeignKey(x => x.ChoreographerId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceStyle).WithMany(x => x.Trainings).HasForeignKey(x => x.DanceStyleId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceHall).WithMany(x => x.Trainings).HasForeignKey(x => x.DanceHallId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<Price>(entity =>
        {
            entity.ToTable("prices", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Name).HasColumnName("Name").HasColumnType("character varying");
            entity.Property(x => x.NameCleared).HasColumnName("NameCleared").HasColumnType("character varying");
            entity.Property(x => x.PriceValue).HasColumnName("Price").HasColumnType("bigint");
            entity.Property(x => x.IsIndividual).HasColumnName("IsIndividual").HasColumnType("boolean");
        });

        modelBuilder.Entity<Media>(entity =>
        {
            entity.ToTable("medias", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Path).HasColumnName("path").HasColumnType("character varying");
            entity.Property(x => x.MediaTypeId).HasColumnName("mediaTypeId").HasColumnType("bigint");
            entity.Property(x => x.Bytes).HasColumnName("bytes").HasColumnType("bytea");
            entity.HasOne(x => x.MediaType).WithMany(x => x.Medias).HasForeignKey(x => x.MediaTypeId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<MediaFile>(entity =>
        {
            entity.ToTable("mediaFiles", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid");
            entity.Property(x => x.FileName).HasColumnName("fileName").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.ObjectKey).HasColumnName("objectKey").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.ContentType).HasColumnName("contentType").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.Size).HasColumnName("size").HasColumnType("bigint");
            entity.Property(x => x.CreatedAt).HasColumnName("createdAt").HasColumnType("timestamp with time zone");
            entity.Property(x => x.UpdatedAt).HasColumnName("updatedAt").HasColumnType("timestamp with time zone");
            entity.Property(x => x.IsDeleted).HasColumnName("isDeleted").HasColumnType("boolean");
            entity.Property(x => x.PreviewObjectKey).HasColumnName("previewObjectKey").HasColumnType("character varying");
        });

        modelBuilder.Entity<MediaAttachment>(entity =>
        {
            entity.ToTable("mediaAttachments", "public");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.MediaFileId).HasColumnName("mediaFileId").HasColumnType("uuid");
            entity.Property(x => x.DanceStyleId).HasColumnName("danceStyleId").HasColumnType("integer");
            entity.Property(x => x.UserId).HasColumnName("userId").HasColumnType("bigint");
            entity.Property(x => x.GroupId).HasColumnName("groupId").HasColumnType("bigint");
            entity.Property(x => x.Type).HasColumnName("type").HasColumnType("integer");
            entity.Property(x => x.Order).HasColumnName("order").HasColumnType("integer");
            entity.HasOne(x => x.MediaFile).WithMany(x => x.Attachments).HasForeignKey(x => x.MediaFileId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.DanceStyle).WithMany().HasForeignKey(x => x.DanceStyleId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<MediaType>(entity =>
        {
            entity.ToTable("mediaTypes", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Name).HasColumnName("name").HasColumnType("character varying");
        });

        modelBuilder.Entity<GroupMedia>(entity =>
        {
            entity.ToTable("groupMedias", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.GroupId).HasColumnName("groupId").HasColumnType("bigint");
            entity.Property(x => x.MediaId).HasColumnName("mediaId").HasColumnType("bigint");
            entity.HasOne(x => x.Group).WithMany(x => x.GroupMedias).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.ClientNoAction);
            entity.HasOne(x => x.Media).WithMany(x => x.GroupMedias).HasForeignKey(x => x.MediaId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.ToTable("news", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.Caption).HasColumnName("caption").HasColumnType("character varying");
            entity.Property(x => x.UserId).HasColumnName("userId").HasColumnType("bigint");
            entity.Property(x => x.MediaGroupId).HasColumnName("mediaGroupId").HasColumnType("character varying");
            entity.Property(x => x.IsSending).HasColumnName("isSending").HasColumnType("boolean");
            entity.HasOne(x => x.User).WithMany(x => x.News).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<NewMedia>(entity =>
        {
            entity.ToTable("newMedia", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.NewsId).HasColumnName("newsId").HasColumnType("bigint");
            entity.Property(x => x.Filename).HasColumnName("filename").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.ContentType).HasColumnName("contentType").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.MediaGroupId).HasColumnName("mediaGroupId").HasColumnType("character varying");
            entity.Property(x => x.Width).HasColumnName("width").HasColumnType("bigint");
            entity.Property(x => x.Height).HasColumnName("height").HasColumnType("bigint");
            entity.HasOne(x => x.News).WithMany(x => x.NewMedia).HasForeignKey(x => x.NewsId).OnDelete(DeleteBehavior.ClientNoAction);
        });

        modelBuilder.Entity<UserTelebotRequest>(entity =>
        {
            entity.ToTable("userTelebotRequests", "public"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").HasColumnType("bigint");
            entity.Property(x => x.UserTelegramBotId).HasColumnName("userTelegramBotId").HasColumnType("character varying").IsRequired();
            entity.Property(x => x.LastRequest).HasColumnName("lastRequest").HasColumnType("character varying").IsRequired();
        });
    }
}
