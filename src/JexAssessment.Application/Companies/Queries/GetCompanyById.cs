using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Application.Companies.Queries;

/// <summary>One company with all its vacancies, active and inactive (back-office view).</summary>
public sealed record GetCompanyByIdQuery(Guid Id) : IRequest<CompanyWithVacanciesDto>;

public sealed class GetCompanyByIdHandler(IAppDbContext db) : IRequestHandler<GetCompanyByIdQuery, CompanyWithVacanciesDto>
{
    public async Task<CompanyWithVacanciesDto> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken) =>
        await db.Companies
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CompanyWithVacanciesDto(
                c.Id,
                c.Name,
                new AddressDto(c.Address.Street, c.Address.PostalCode, c.Address.City),
                c.Vacancies
                    .OrderBy(v => v.Title)
                    .Select(v => new VacancyDto(v.Id, v.CompanyId, v.Title, v.Description, v.IsActive))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(nameof(Company), request.Id);
}
