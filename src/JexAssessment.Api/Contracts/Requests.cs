using JexAssessment.Application.Companies;

namespace JexAssessment.Api.Contracts;

public sealed record CreateCompanyRequest(string Name, AddressDto Address);

public sealed record UpdateCompanyRequest(string Name, AddressDto Address);

public sealed record CreateVacancyRequest(string Title, string? Description);

public sealed record UpdateVacancyRequest(string Title, string? Description, bool IsActive);

public sealed record CreatedResponse(Guid Id);
