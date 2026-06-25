using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Rooms.Commands.AdvanceRoomStatus;

public class AdvanceRoomStatusCommandHandler
    : IRequestHandler<AdvanceRoomStatusCommand, Result>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdvanceRoomStatusCommandHandler(
        IRoomRepository roomRepository,
        IEnrollmentRepository enrollmentRepository,
        IUnitOfWork unitOfWork)
    {
        _roomRepository = roomRepository;
        _enrollmentRepository = enrollmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AdvanceRoomStatusCommand request,
        CancellationToken cancellationToken)
    {
        var room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
            return Result.Failure("Room not found.");

        switch (room.Status)
        {
            case "NotStarted":
                {
                    room.StartEnrollment();
                    _roomRepository.Update(room);

                    await _unitOfWork.CommitAsync(cancellationToken);
                    return Result.Success();
                }

            case "Started":
                {
                    var enrollments = await _enrollmentRepository
                        .GetRegisteredByRoomIdAsync(request.RoomId, cancellationToken);

                    if (!enrollments.Any())
                        return Result.Failure("No registered enrollments found in this room.");

                    room.StartTeaching();
                    _roomRepository.Update(room);

                    foreach (var enrollment in enrollments)
                    {
                        enrollment.StartProgress();
                        _enrollmentRepository.Update(enrollment);
                    }

                    await _unitOfWork.CommitAsync(cancellationToken);
                    return Result.Success();
                }

            case "InProgress":
                {
                    var enrollments = await _enrollmentRepository
                        .GetRoomEnrollmentsWithGradeComponentsAsync(request.RoomId, cancellationToken);

                    room.Complete();
                    _roomRepository.Update(room);

                    foreach (var enrollment in enrollments)
                    {
                        if (enrollment.Status == "InProgress")
                        {
                            enrollment.Complete();
                            _enrollmentRepository.Update(enrollment);
                        }
                    }

                    await _unitOfWork.CommitAsync(cancellationToken);
                    return Result.Success();
                }

            case "Completed":
                return Result.Failure("Room is already completed.");

            default:
                return Result.Failure($"Invalid room status: {room.Status}");
        }
    }
}