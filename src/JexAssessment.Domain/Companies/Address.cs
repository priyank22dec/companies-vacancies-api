using JexAssessment.Domain.Common;

namespace JexAssessment.Domain.Companies;

public sealed record Address
{
    public string Street { get; }
    public string PostalCode { get; }
    public string City { get; }

    public Address(string street, string postalCode, string city)
    {
        if (string.IsNullOrWhiteSpace(street)) throw new DomainException("Street is required.");
        if (string.IsNullOrWhiteSpace(postalCode)) throw new DomainException("Postal code is required.");
        if (string.IsNullOrWhiteSpace(city)) throw new DomainException("City is required.");

        Street = street.Trim();
        PostalCode = postalCode.Trim().ToUpperInvariant();
        City = city.Trim();
    }
}
