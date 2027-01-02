namespace DelArtHub.Data.Entities;

public sealed class AdminRefreshToken
{
    public string TokenHash { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string SessionVersion { get; set; } = null!;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
}
