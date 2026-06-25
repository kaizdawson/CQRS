using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Rooms.Commands.CreateRoom;
using StudentManagement.Application.Rooms.Commands.UpdateRoom;
using StudentManagement.Application.Rooms.Commands.DeleteRoom;
using StudentManagement.Application.Rooms.Queries.GetRoomById;
using StudentManagement.Application.Rooms.Queries.GetRooms;
using StudentManagement.Application.Rooms.Queries.GetRoomEnrollments;
using StudentManagement.Application.Rooms.Commands.AdvanceRoomStatus;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRoomCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateRoomRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new UpdateRoomCommand(id,request.RoomCode, request.Name, request.MinEnrollment, request.MaxEnrollment),
            cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteRoomCommand(id), cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList(
        [FromQuery] string? keyword,
        [FromQuery] Guid? courseId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetRoomsQuery(keyword, courseId, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRoomByIdQuery(id), cancellationToken);
        return result.Succeeded ? Ok(result) : NotFound(result);
    }



    [HttpGet("{id:guid}/enrollments")]
    public async Task<IActionResult> GetEnrollments(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRoomEnrollmentsQuery(id), cancellationToken);

        return result.Succeeded
            ? Ok(result)
            : NotFound(result);
    }

    [HttpPatch("{id:guid}/advance-status")]
    public async Task<IActionResult> AdvanceStatus(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new AdvanceRoomStatusCommand(id), cancellationToken);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    public class UpdateRoomRequest
    {
        public string RoomCode { get; set; } = default!;
        public string Name { get; set; } = default!;

        public int MinEnrollment { get; set; }
        public int MaxEnrollment { get; set; }
    }
}