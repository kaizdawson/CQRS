using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Courses.Commands.CreateCourse;
using StudentManagement.Application.Courses.Commands.UpdateCourse;
using StudentManagement.Application.Courses.Queries.GetCourseById;
using StudentManagement.Application.Courses.Queries.GetCourseEnrollments;
using StudentManagement.Application.Courses.Queries.GetCourseGradebook;
using StudentManagement.Application.Courses.Queries.GetCourseGradeTemplates;
using StudentManagement.Application.Courses.Queries.GetCourses;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CoursesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var command = BuildCreateCommand(request);
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var command = BuildUpdateCommand(id, request);
        var result = await _mediator.Send(command, cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses(
        [FromQuery] string? keyword,
        [FromQuery] string? status,
        [FromQuery] Guid? departmentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCoursesQuery(keyword, status, departmentId, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCourseByIdQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }

    [HttpGet("{id:guid}/enrollments")]
    public async Task<IActionResult> GetEnrollments(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCourseEnrollmentsQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }


    [HttpGet("{id:guid}/gradebook")]
    public async Task<IActionResult> GetGradebook(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCourseGradebookQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }


    [HttpGet("{id:guid}/grade-templates")]
    public async Task<IActionResult> GetGradeTemplates(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCourseGradeTemplatesQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }

    private static CreateCourseCommand BuildCreateCommand(CreateCourseRequest request)
    {
        var gradeTemplates = request.GradeTemplates
            .Select(x => new CreateCourseGradeTemplateItem(
                x.ComponentName,
                x.Weight))
            .ToList();

        return new CreateCourseCommand(
            request.CourseCode,
            request.Title,
            request.Credits,
            request.DepartmentId,
            request.SemesterId,
            request.Prerequisites ?? [],
            gradeTemplates);
    }

    private static UpdateCourseCommand BuildUpdateCommand(Guid id, UpdateCourseRequest request)
    {
        var gradeTemplates = request.GradeTemplates
            .Select(x => new UpdateCourseGradeTemplateItem(
                x.ComponentName,
                x.Weight))
            .ToList();

        return new UpdateCourseCommand(
            id,
            request.Title,
            request.Credits,
            request.DepartmentId,
            request.SemesterId,
            request.Prerequisites ?? [],
            gradeTemplates);
    }

    public class CreateCourseRequest
    {
        public string CourseCode { get; set; } = default!;
        public string Title { get; set; } = default!;
        public int Credits { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid SemesterId { get; set; }
        public List<string> Prerequisites { get; set; } = [];
        public List<CourseGradeTemplateRequest> GradeTemplates { get; set; } = [];
    }

    public class UpdateCourseRequest
    {
        public string Title { get; set; } = default!;
        public int Credits { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid SemesterId { get; set; }
        public List<string> Prerequisites { get; set; } = [];
        public List<CourseGradeTemplateRequest> GradeTemplates { get; set; } = [];
    }

    public class CourseGradeTemplateRequest
    {
        public string ComponentName { get; set; } = default!;
        public decimal Weight { get; set; }
    }
}