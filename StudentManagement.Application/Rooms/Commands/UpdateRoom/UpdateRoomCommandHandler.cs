using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.UpdateRoom;

public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand, Result>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRoomCommandHandler(
        IRoomRepository roomRepository,
        IUnitOfWork unitOfWork)
    {
        _roomRepository = roomRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.Id, cancellationToken);
        if (room is null)
            return Result.Failure("Room not found.");

        var existingRoom = await _roomRepository.GetByRoomCodeAsync(request.RoomCode.Trim(), cancellationToken);
        if (existingRoom is not null && existingRoom.Id != request.Id)
            return Result.Failure("Room code already exists.");

        var currentEnrollmentCount = await _roomRepository.GetEnrollmentCountAsync(request.Id, cancellationToken);

        room.Update(
            request.RoomCode,
            request.Name,
            request.MinEnrollment,
            request.MaxEnrollment,
            currentEnrollmentCount);

        _roomRepository.Update(room);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}