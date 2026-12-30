using JexAssessment.Api.Contracts;
using JexAssessment.Application.Companies;
using JexAssessment.Application.Vacancies.Commands;
using JexAssessment.Application.Vacancies.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JexAssessment.Api.Controllers;

/// <summary>Back-office management of vacancies; new vacancies are created under their company.</summary>
[ApiController]
[Route("api/vacancies")]
[Produces("application/json")]
public sealed class VacanciesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<VacancyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? companyId, [FromQuery] bool? isActive, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetVacanciesQuery(companyId, isActive), cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<VacancyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetVacancyByIdQuery(id), cancellationToken));

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateVacancyRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateVacancyCommand(id, request.Title, request.Description, request.IsActive), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteVacancyCommand(id), cancellationToken);
        return NoContent();
    }
}
