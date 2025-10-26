using DonatingIsLife.Domain.Common;

namespace DonatingIsLife.Domain.Entities;

public class BloodCenterAlternativeVacancy : BaseEntity
{
    public DateOnly Date { get; set; }
    public int AvailableAmount { get; set; }
    public string? Reason { get; set; }
    public bool Blocked { get; set; }

    // Navigation properties
    public Guid BloodCenterId { get; set; }
    public BloodCenter BloodCenter { get; set; } = null!;
}
