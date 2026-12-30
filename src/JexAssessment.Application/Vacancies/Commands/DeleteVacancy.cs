using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Vacancies.Commands;

public sealed record DeleteVacancyCommand(Guid Id) : IRequest;

public sealed class DeleteVacancyHandler(IAppDbContext db) : IRequestHandler<DeleteVacancyCommand>
{
    public async Task Handle(DeleteVacancyCommand request, CancellationToken cancellationToken)
    {
        var vacancy = await db.Vacancies.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Vacancy), request.Id);

        db.Vacancies.Remove(vacancy);
        await db.SaveChangesAsync(cancellationToken);
    }
}
