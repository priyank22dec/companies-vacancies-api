using FluentValidation;
using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Vacancies.Commands;

public sealed record UpdateVacancyCommand(Guid Id, string Title, string? Description, bool IsActive) : IRequest;

public sealed class UpdateVacancyValidator : AbstractValidator<UpdateVacancyCommand>
{
    public UpdateVacancyValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
    }
}

public sealed class UpdateVacancyHandler(IAppDbContext db) : IRequestHandler<UpdateVacancyCommand>
{
    public async Task Handle(UpdateVacancyCommand request, CancellationToken cancellationToken)
    {
        var vacancy = await db.Vacancies.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Vacancy), request.Id);

        vacancy.Update(request.Title, request.Description);
        if (request.IsActive)
        {
            vacancy.Activate();
        }
        else
        {
            vacancy.Deactivate();
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
