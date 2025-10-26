using DonatingIsLife.Domain.Common;
using DonatingIsLife.Domain.Enums;

namespace DonatingIsLife.Domain.Entities;

public class BloodDonation : BaseEntity
{
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly ScheduledTime { get; set; }
    public BloodDonationStatus Status { get; set; } = BloodDonationStatus.Scheduled;
    public string? Notes { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    // Navigation properties
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid SlotConfigurationId { get; set; }
    public BloodCenterConfigurationVacancy SlotConfiguration { get; set; } = null!;
}
