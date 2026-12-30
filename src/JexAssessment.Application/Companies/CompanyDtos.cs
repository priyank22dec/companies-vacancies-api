namespace JexAssessment.Application.Companies;

public sealed record AddressDto(string Street, string PostalCode, string City);

public sealed record VacancyDto(Guid Id, Guid CompanyId, string Title, string? Description, bool IsActive);

public sealed record CompanyDto(Guid Id, string Name, AddressDto Address);

public sealed record CompanyWithVacanciesDto(Guid Id, string Name, AddressDto Address, IReadOnlyList<VacancyDto> Vacancies);
