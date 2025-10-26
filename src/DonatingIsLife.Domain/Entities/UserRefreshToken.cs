using DonatingIsLife.Domain.Common;

namespace DonatingIsLife.Domain.Entities;

public class UserRefreshToken : BaseEntity
{
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;
    public DateTime? RevokedAt { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    // Navigation properties
    public Guid UserAuthId { get; set; }
    public UserAuth UserAuth { get; set; } = null!;
}
