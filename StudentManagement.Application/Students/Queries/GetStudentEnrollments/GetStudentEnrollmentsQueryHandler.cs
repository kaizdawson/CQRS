using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudentEnrollments;

public class GetStudentEnrollmentsQueryHandler
    : IRequestHandler<GetStudentEnrollmentsQuery, Result<List<StudentEnrollmentDto>>>
{
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetStudentEnrollmentsQueryHandler(IEnrollmentReadRepository enrollmentReadRepository)
    {
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<List<StudentEnrollmentDto>>> Handle(
        GetStudentEnrollmentsQuery request,
        CancellationToken cancellationToken)
    {
        var enrollments = await _enrollmentReadRepository
            .GetByStudentIdAsync(request.StudentId, cancellationToken);

        var result = enrollments.Select(e => new StudentEnrollmentDto
        {
            EnrollmentId = e.EnrollmentId,
            CourseId = e.CourseId,
            CourseCode = e.CourseCode,
            CourseName = e.CourseTitle,
            Credits = e.CourseCredits,
            SemesterId = e.SemesterId,
            SemesterName = e.SemesterName,
            EnrolledAt = e.RegisteredAt,
            Status = e.Status,
            Grade = e.Grade
        }).ToList();

        return Result<List<StudentEnrollmentDto>>.Success(result);
    }
}