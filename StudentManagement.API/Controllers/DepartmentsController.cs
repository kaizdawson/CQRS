using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Departments.Commands.CreateDepartment;
using StudentManagement.Application.Departments.Commands.DeleteDepartment;
using StudentManagement.Application.Departments.Commands.UpdateDepartment;
using StudentManagement.Application.Departments.Queries.GetAllDepartments;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DepartmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDepartmentCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDepartmentRequest request)
    {
        var command = new UpdateDepartmentCommand(id, request.Name, request.HeadOfDepartment);
        var result = await _mediator.Send(command);

        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteDepartmentCommand(id));
        if (!result.Succeeded)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllDepartmentsQuery());
        return Ok(result);
    }
}

public class UpdateDepartmentRequest
{
    public string Name { get; set; } = default!;
    public string HeadOfDepartment { get; set; } = default!;
}