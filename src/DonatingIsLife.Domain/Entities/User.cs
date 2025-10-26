using DonatingIsLife.Domain.Common;
using DonatingIsLife.Domain.Enums;

namespace DonatingIsLife.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateOnly? BirthDate { get; set; }
    public Gender? Gender { get; set; }
    public BloodType? BloodType { get; set; }
    public RhFactor? RhFactor { get; set; }
    public UserType UserType { get; set; } = Enums.UserType.Donor;

    // Navigation properties
    public Guid? AddressId { get; set; }
    public Address? Address { get; set; }

    public ICollection<UserAuth> UserAuths { get; set; } = new List<UserAuth>();
    public ICollection<BloodDonation> BloodDonations { get; set; } = new List<BloodDonation>();
}
