using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.CreateRoom;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, Result<Guid>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRoomCommandHandler(
        IRoomRepository roomRepository,
        ICourseRepository courseRepository,
        IUnitOfWork unitOfWork)
    {
        _roomRepository = roomRepository;
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result<Guid>.Failure("Course not found.");

        var existingRoom = await _roomRepository.GetByRoomCodeAsync(request.RoomCode.Trim(), cancellationToken);
        if (existingRoom is not null)
            return Result<Guid>.Failure("Room code already exists.");

        var room = Domain.Rooms.Room.Create(
            request.RoomCode,
            request.Name,
            request.CourseId,
            request.MinEnrollment,
            request.MaxEnrollment,
            "system");

        await _roomRepository.AddAsync(room, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(room.Id);
    }
}