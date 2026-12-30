using JexAssessment.Domain.Companies;
using Microsoft.EntityFrameworkCore;

namespace JexAssessment.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Company> Companies { get; }

    DbSet<Vacancy> Vacancies { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
