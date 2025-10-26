using DonatingIsLife.Domain.Common;
using DonatingIsLife.Domain.Enums;

namespace DonatingIsLife.Domain.Entities;

public class BloodCenterConfigurationVacancy : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public RecurrenceType RecurrenceType { get; set; }
    public string? Weekdays { get; set; } // JSON array of weekdays [0-6] where 0 is Sunday
    public int SlotsPerDay { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool Active { get; set; } = true;

    // Navigation properties
    public Guid BloodCenterId { get; set; }
    public BloodCenter BloodCenter { get; set; } = null!;

    public Guid? AddressId { get; set; }
    public Address? Address { get; set; }

    public ICollection<BloodDonation> BloodDonations { get; set; } = new List<BloodDonation>();
}
