using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Semesters.Commands.CreateSemester;
using StudentManagement.Application.Semesters.Commands.UpdateSemester;
using StudentManagement.Application.Semesters.Queries.GetSemesterById;
using StudentManagement.Application.Semesters.Queries.GetSemesters;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SemestersController : ControllerBase
{
    private readonly IMediator _mediator;

    public SemestersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSemesterCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
    Guid id,
    [FromBody] UpdateSemesterCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("Id mismatch...");

        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSemestersQuery(), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSemesterByIdQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }
}