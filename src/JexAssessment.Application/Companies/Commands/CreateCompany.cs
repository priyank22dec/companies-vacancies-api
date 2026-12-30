using FluentValidation;
using JexAssessment.Application.Common.Interfaces;
using JexAssessment.Domain.Companies;
using MediatR;

namespace JexAssessment.Application.Companies.Commands;

public sealed record CreateCompanyCommand(string Name, AddressDto Address) : IRequest<Guid>;

public sealed class CreateCompanyValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).NotNull().SetValidator(new AddressValidator());
    }
}

public sealed class CreateCompanyHandler(IAppDbContext db) : IRequestHandler<CreateCompanyCommand, Guid>
{
    public async Task<Guid> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var address = new Address(request.Address.Street, request.Address.PostalCode, request.Address.City);
        var company = new Company(request.Name, address);

        db.Companies.Add(company);
        await db.SaveChangesAsync(cancellationToken);

        return company.Id;
    }
}
