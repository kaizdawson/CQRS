using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Enrollments.Commands.DropEnrollment;
using StudentManagement.Application.Enrollments.Commands.EnrollStudent;
using StudentManagement.Application.Enrollments.Queries.GetEnrollmentById;
using StudentManagement.Application.Grades.Commands.RecordGrade;
using StudentManagement.Application.Grades.Commands.UpdateGrade;
using StudentManagement.Application.Grades.Queries.GetEnrollmentGradeTemplate;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EnrollmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(
        [FromBody] EnrollStudentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Drop(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DropEnrollmentCommand(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPost("{id:guid}/grade")]
    public async Task<IActionResult> RecordGrade(
        Guid id,
        [FromBody] RecordGradeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RecordGradeCommand(
            id,
            request.CourseGradeTemplateId,
            request.Score,
            request.Description);

        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("{id:guid}/grade")]
    public async Task<IActionResult> UpdateGrade(
        Guid id,
        [FromBody] UpdateGradeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateGradeCommand(
            id,
            request.CourseGradeTemplateId,
            request.Score,
            request.Description);

        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetEnrollmentByIdQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }


    [HttpGet("{id:guid}/grade-template")]
    public async Task<IActionResult> GetGradeTemplate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetEnrollmentGradeTemplateQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }
    public class RecordGradeRequest
    {
        public Guid CourseGradeTemplateId { get; set; }
        public decimal Score { get; set; }

        public string? Description { get; set; }
    }

    public class UpdateGradeRequest
    {
        public Guid CourseGradeTemplateId { get; set; }
        public decimal Score { get; set; }

        public string? Description { get; set; }
    }
}