using DonatingIsLife.Domain.Common;
using DonatingIsLife.Domain.Enums;

namespace DonatingIsLife.Domain.Entities;

public class UserAuth : BaseEntity
{
    public AuthProvider Provider { get; set; }
    public string ProviderUid { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public UserAuthStatus Status { get; set; } = UserAuthStatus.Active;
    public DateTime? LastLogin { get; set; }
    public bool EmailVerified { get; set; } = false;

    // Navigation properties
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<UserRefreshToken> RefreshTokens { get; set; } = new List<UserRefreshToken>();
    public ICollection<EmailVerificationCode> EmailVerificationCodes { get; set; } = new List<EmailVerificationCode>();
}
