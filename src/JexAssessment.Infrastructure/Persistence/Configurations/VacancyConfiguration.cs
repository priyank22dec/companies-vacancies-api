using JexAssessment.Domain.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JexAssessment.Infrastructure.Persistence.Configurations;

public sealed class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.ToTable("Vacancies");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();

        builder.Property(v => v.Title).HasMaxLength(200).IsRequired();
        builder.Property(v => v.Description).HasMaxLength(4000);
        builder.Property(v => v.IsActive).IsRequired();

        // Supports the "companies with at least one active vacancy" query.
        builder.HasIndex(v => new { v.CompanyId, v.IsActive });
    }
}
