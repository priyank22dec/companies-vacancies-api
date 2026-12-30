using FluentValidation;
using JexAssessment.Application.Common.Exceptions;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Companies.Commands;

public sealed record UpdateCompanyCommand(Guid Id, string Name, AddressDto Address) : IRequest;

public sealed class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).NotNull().SetValidator(new AddressValidator());
    }
}

public sealed class UpdateCompanyHandler(IAppDbContext db) : IRequestHandler<UpdateCompanyCommand>
{
    public async Task Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await db.Companies.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.Id);

        company.Rename(request.Name);
        company.Relocate(new Address(request.Address.Street, request.Address.PostalCode, request.Address.City));

        await db.SaveChangesAsync(cancellationToken);
    }
}
