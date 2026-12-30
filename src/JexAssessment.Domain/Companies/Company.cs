using JexAssessment.Domain.Common;

namespace JexAssessment.Domain.Companies;

public sealed class Company : Entity
{
    private readonly List<Vacancy> _vacancies = [];

    public string Name { get; private set; } = string.Empty;
    public Address Address { get; private set; } = null!;
    public IReadOnlyCollection<Vacancy> Vacancies => _vacancies.AsReadOnly();

    private Company() { }

    public Company(string name, Address address)
    {
        Rename(name);
        Address = address;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Company name is required.");
        Name = name.Trim();
    }

    public void Relocate(Address address) => Address = address;

    public Vacancy AddVacancy(string title, string? description)
    {
        var vacancy = new Vacancy(Id, title, description);
        _vacancies.Add(vacancy);
        return vacancy;
    }

    public void RemoveVacancy(Guid vacancyId)
    {
        var vacancy = _vacancies.SingleOrDefault(v => v.Id == vacancyId)
            ?? throw new DomainException("Vacancy not found for this company.");
        _vacancies.Remove(vacancy);
    }

    public bool HasActiveVacancy => _vacancies.Any(v => v.IsActive);
}
