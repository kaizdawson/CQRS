using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourseEnrollments;

public class GetCourseEnrollmentsQueryHandler
    : IRequestHandler<GetCourseEnrollmentsQuery, Result<List<CourseEnrollmentDto>>>
{
    private readonly ICourseReadRepository _courseReadRepository;
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetCourseEnrollmentsQueryHandler(
        ICourseReadRepository courseReadRepository,
        IEnrollmentReadRepository enrollmentReadRepository)
    {
        _courseReadRepository = courseReadRepository;
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<List<CourseEnrollmentDto>>> Handle(
        GetCourseEnrollmentsQuery request,
        CancellationToken cancellationToken)
    {
        var course = await _courseReadRepository.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result<List<CourseEnrollmentDto>>.Failure("Course not found.");

        var enrollments = await _enrollmentReadRepository
            .GetByCourseIdAsync(request.CourseId, cancellationToken);

        var result = enrollments.Select(x => new CourseEnrollmentDto
        {
            EnrollmentId = x.EnrollmentId,
            StudentId = x.StudentId,
            StudentCode = x.StudentCode,
            FullName = x.StudentName,
            Email = x.Email,
            SemesterId = x.SemesterId,
            SemesterName = x.SemesterName,
            Status = x.Status,
            RegisteredAt = x.RegisteredAt,
            Grade = x.Grade
        }).ToList();

        return Result<List<CourseEnrollmentDto>>.Success(result);
    }
}