using DonatingIsLife.Domain.Common;

namespace DonatingIsLife.Domain.Entities;

public class BloodCenter : BaseEntity
{
    public string LegalName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? OperatingHours { get; set; }

    // Navigation properties
    public Guid AddressId { get; set; }
    public Address Address { get; set; } = null!;

    public ICollection<BloodCenterConfigurationVacancy> ConfigurationVacancies { get; set; } = new List<BloodCenterConfigurationVacancy>();
    public ICollection<BloodCenterAlternativeVacancy> AlternativeVacancies { get; set; } = new List<BloodCenterAlternativeVacancy>();
}
