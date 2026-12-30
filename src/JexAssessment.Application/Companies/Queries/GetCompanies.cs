using JexAssessment.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Application.Companies.Queries;

public sealed record GetCompaniesQuery : IRequest<IReadOnlyList<CompanyDto>>;

public sealed class GetCompaniesHandler(IAppDbContext db) : IRequestHandler<GetCompaniesQuery, IReadOnlyList<CompanyDto>>
{
    public async Task<IReadOnlyList<CompanyDto>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken) =>
        await db.Companies
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CompanyDto(c.Id, c.Name, new AddressDto(c.Address.Street, c.Address.PostalCode, c.Address.City)))
            .ToListAsync(cancellationToken);
}
