using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.DeleteRoom;

public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand, Result>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRoomCommandHandler(
        IRoomRepository roomRepository,
        IEnrollmentRepository enrollmentRepository,
        IUnitOfWork unitOfWork)
    {
        _roomRepository = roomRepository;
        _enrollmentRepository = enrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.Id, cancellationToken);
        if (room is null)
            return Result.Failure("Room not found.");

        var hasEnrollments = await _enrollmentRepository.HasAnyByRoomAsync(request.Id, cancellationToken);
        if (hasEnrollments)
            return Result.Failure("Cannot delete room because it already has enrollments.");

        room.RaiseDeletedEvent();
        _roomRepository.Remove(room);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}