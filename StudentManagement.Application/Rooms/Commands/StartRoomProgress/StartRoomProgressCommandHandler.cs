using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.StartRoomProgress;

public class StartRoomProgressCommandHandler
    : IRequestHandler<StartRoomProgressCommand, Result>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StartRoomProgressCommandHandler(
        IRoomRepository roomRepository,
        IEnrollmentRepository enrollmentRepository,
        IUnitOfWork unitOfWork)
    {
        _roomRepository = roomRepository;
        _enrollmentRepository = enrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        StartRoomProgressCommand request,
        CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
            return Result.Failure("Room not found.");

        var enrollments = await _enrollmentRepository
            .GetRegisteredByRoomIdAsync(request.RoomId, cancellationToken);

        if (!enrollments.Any())
            return Result.Failure("No registered enrollments found in this room.");

        foreach (var enrollment in enrollments)
        {
            enrollment.StartProgress();
            _enrollmentRepository.Update(enrollment);
        }

        await _unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();
    }
}