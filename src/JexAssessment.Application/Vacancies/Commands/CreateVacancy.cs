using FluentValidation;
using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Vacancies.Commands;

/// <summary>User stories 1 and 3: creates an active vacancy for a company; only the title is required.</summary>
public sealed record CreateVacancyCommand(Guid CompanyId, string Title, string? Description) : IRequest<Guid>;

public sealed class CreateVacancyValidator : AbstractValidator<CreateVacancyCommand>
{
    public CreateVacancyValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
    }
}

public sealed class CreateVacancyHandler(IAppDbContext db) : IRequestHandler<CreateVacancyCommand, Guid>
{
    public async Task<Guid> Handle(CreateVacancyCommand request, CancellationToken cancellationToken)
    {
        var company = await db.Companies.FindAsync([request.CompanyId], cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        var vacancy = company.AddVacancy(request.Title, request.Description);
        // The vacancy has a client-generated key, so it is added explicitly rather than left to change detection.
        db.Vacancies.Add(vacancy);
        await db.SaveChangesAsync(cancellationToken);

        return vacancy.Id;
    }
}
