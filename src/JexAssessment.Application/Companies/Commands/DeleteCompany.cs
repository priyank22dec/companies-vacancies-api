using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Companies.Commands;

/// <summary>Deletes a company; its vacancies are deleted with it (cascade).</summary>
public sealed record DeleteCompanyCommand(Guid Id) : IRequest;

public sealed class DeleteCompanyHandler(IAppDbContext db) : IRequestHandler<DeleteCompanyCommand>
{
    public async Task Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await db.Companies.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.Id);

        db.Companies.Remove(company);
        await db.SaveChangesAsync(cancellationToken);
    }
}
