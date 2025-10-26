using DonatingIsLife.Domain.Common;

namespace DonatingIsLife.Domain.Entities;

public class EmailVerificationCode : BaseEntity
{
    public string CodeHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }
    public int AttemptCount { get; set; } = 0;

    // Navigation properties
    public Guid UserAuthId { get; set; }
    public UserAuth UserAuth { get; set; } = null!;
}
