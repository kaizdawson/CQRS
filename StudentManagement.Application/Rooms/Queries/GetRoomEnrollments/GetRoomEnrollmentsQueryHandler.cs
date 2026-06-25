using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;

namespace StudentManagement.Application.Rooms.Queries.GetRoomEnrollments;

public class GetRoomEnrollmentsQueryHandler
    : IRequestHandler<GetRoomEnrollmentsQuery, Result<List<RoomEnrollmentDto>>>
{
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetRoomEnrollmentsQueryHandler(
        IEnrollmentReadRepository enrollmentReadRepository)
    {
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<List<RoomEnrollmentDto>>> Handle(
        GetRoomEnrollmentsQuery request,
        CancellationToken cancellationToken)
    {
        var enrollments = await _enrollmentReadRepository
            .GetByRoomIdAsync(request.RoomId, cancellationToken);

        var result = enrollments.Select(e => new RoomEnrollmentDto
        {
            EnrollmentId = e.EnrollmentId,
            StudentId = e.StudentId,
            StudentCode = e.StudentCode,
            StudentName = e.StudentName,
            Email = e.Email,

            SemesterId = e.SemesterId,
            SemesterName = e.SemesterName,
            AcademicYear = e.AcademicYear,

            Status = e.Status,
            Grade = e.Grade,

            RegisteredAt = e.RegisteredAt,
            UpdatedAt = e.UpdatedAt
        }).ToList();

        return Result<List<RoomEnrollmentDto>>.Success(result);
    }
}