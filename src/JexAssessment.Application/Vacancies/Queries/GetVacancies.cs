using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Application.Companies;
using JexAssessment.Domain.Companies;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Application.Vacancies.Queries;

/// <summary>All vacancies, optionally for one company and/or only active ones (back-office view).</summary>
public sealed record GetVacanciesQuery(Guid? CompanyId, bool? IsActive) : IRequest<IReadOnlyList<VacancyDto>>;

public sealed class GetVacanciesHandler(IAppDbContext db) : IRequestHandler<GetVacanciesQuery, IReadOnlyList<VacancyDto>>
{
    public async Task<IReadOnlyList<VacancyDto>> Handle(GetVacanciesQuery request, CancellationToken cancellationToken)
    {
        var query = db.Vacancies.AsNoTracking();

        if (request.CompanyId is { } companyId)
        {
            query = query.Where(v => v.CompanyId == companyId);
        }

        if (request.IsActive is { } isActive)
        {
            query = query.Where(v => v.IsActive == isActive);
        }

        return await query
            .OrderBy(v => v.Title)
            .Select(v => new VacancyDto(v.Id, v.CompanyId, v.Title, v.Description, v.IsActive))
            .ToListAsync(cancellationToken);
    }
}

public sealed record GetVacancyByIdQuery(Guid Id) : IRequest<VacancyDto>;

public sealed class GetVacancyByIdHandler(IAppDbContext db) : IRequestHandler<GetVacancyByIdQuery, VacancyDto>
{
    public async Task<VacancyDto> Handle(GetVacancyByIdQuery request, CancellationToken cancellationToken) =>
        await db.Vacancies
            .AsNoTracking()
            .Where(v => v.Id == request.Id)
            .Select(v => new VacancyDto(v.Id, v.CompanyId, v.Title, v.Description, v.IsActive))
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(nameof(Vacancy), request.Id);
}
