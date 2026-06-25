using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Students.Commands.ChangeStudentStatus;
using StudentManagement.Application.Students.Commands.CreateStudent;
using StudentManagement.Application.Students.Commands.UpdateStudent;
using StudentManagement.Application.Students.Queries.GetStudentById;
using StudentManagement.Application.Students.Queries.GetStudents;
using StudentManagement.Application.Students.Queries.GetStudentGpaHistory;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStudentByIdQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList(
        [FromQuery] string? keyword,
        [FromQuery] string? status,
        [FromQuery] Guid? departmentId,
        [FromQuery] decimal? minGpa,
        [FromQuery] decimal? maxGpa,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetStudentsQuery(keyword, status, departmentId, minGpa, maxGpa, page, pageSize),
            cancellationToken);

        return Ok(result);
    }


    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
    Guid id,
    [FromBody] UpdateStudentRequest request,
    CancellationToken cancellationToken)
    {
        var command = new UpdateStudentCommand(
            id,
            request.FullName,
            request.Email,
            request.DateOfBirth,
            request.DepartmentId);

        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }


    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeStudentStatusRequest request, CancellationToken cancellationToken)
    {
        var command = new ChangeStudentStatusCommand(id, request.Status);
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:guid}/gpa-history")]
    public async Task<IActionResult> GetGpaHistory(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStudentGpaHistoryQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }

    public class UpdateStudentRequest
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Guid DepartmentId { get; set; }
    }

    public class ChangeStudentStatusRequest
    {
        public string Status { get; set; } = default!;
    }
}