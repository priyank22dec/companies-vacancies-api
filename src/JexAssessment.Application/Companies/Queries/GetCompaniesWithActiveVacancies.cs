using JexAssessment.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Application.Companies.Queries;

/// <summary>User story 2: companies with at least one active vacancy, each listing only its active vacancies.</summary>
public sealed record GetCompaniesWithActiveVacanciesQuery : IRequest<IReadOnlyList<CompanyWithVacanciesDto>>;

public sealed class GetCompaniesWithActiveVacanciesHandler(IAppDbContext db)
    : IRequestHandler<GetCompaniesWithActiveVacanciesQuery, IReadOnlyList<CompanyWithVacanciesDto>>
{
    public async Task<IReadOnlyList<CompanyWithVacanciesDto>> Handle(
        GetCompaniesWithActiveVacanciesQuery request, CancellationToken cancellationToken) =>
        await db.Companies
            .AsNoTracking()
            .Where(c => c.Vacancies.Any(v => v.IsActive))
            .OrderBy(c => c.Name)
            .Select(c => new CompanyWithVacanciesDto(
                c.Id,
                c.Name,
                new AddressDto(c.Address.Street, c.Address.PostalCode, c.Address.City),
                c.Vacancies
                    .Where(v => v.IsActive)
                    .OrderBy(v => v.Title)
                    .Select(v => new VacancyDto(v.Id, v.CompanyId, v.Title, v.Description, v.IsActive))
                    .ToList()))
            .ToListAsync(cancellationToken);
}
