using JexAssessment.Api.Contracts;
using JexAssessment.Application.Companies;
using JexAssessment.Application.Companies.Commands;
using JexAssessment.Application.Companies.Queries;
using JexAssessment.Application.Vacancies.Commands;
using JexAssessment.Application.Vacancies.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JexAssessment.Api.Controllers;

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
public sealed class CompaniesController(ISender mediator) : ControllerBase
{
    /// <summary>Back-office: all companies.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CompanyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetCompaniesQuery(), cancellationToken));

    /// <summary>User story 2: companies with at least one active vacancy, each with its active vacancies.</summary>
    [HttpGet("with-active-vacancies")]
    [ProducesResponseType<IReadOnlyList<CompanyWithVacanciesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWithActiveVacancies(CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetCompaniesWithActiveVacanciesQuery(), cancellationToken));

    /// <summary>Back-office: one company with all its vacancies.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<CompanyWithVacanciesDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetCompanyByIdQuery(id), cancellationToken));

    [HttpPost]
    [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateCompanyCommand(request.Name, request.Address), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedResponse(id));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateCompanyRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateCompanyCommand(id, request.Name, request.Address), cancellationToken);
        return NoContent();
    }

    /// <summary>Deletes the company and its vacancies.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCompanyCommand(id), cancellationToken);
        return NoContent();
    }

    /// <summary>User story 3: creates a vacancy for a company; only the title is required.</summary>
    [HttpPost("{companyId:guid}/vacancies")]
    [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateVacancy(Guid companyId, CreateVacancyRequest request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateVacancyCommand(companyId, request.Title, request.Description), cancellationToken);
        return CreatedAtAction(nameof(VacanciesController.GetById), "Vacancies", new { id }, new CreatedResponse(id));
    }

    /// <summary>Back-office: all vacancies of one company.</summary>
    [HttpGet("{companyId:guid}/vacancies")]
    [ProducesResponseType<IReadOnlyList<VacancyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVacancies(Guid companyId, [FromQuery] bool? isActive, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetVacanciesQuery(companyId, isActive), cancellationToken));
}
