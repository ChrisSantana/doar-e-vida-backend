using DonatingIsLife.Domain.Common;

namespace DonatingIsLife.Domain.Entities;

public class Address : BaseEntity
{
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string? Complement { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}
