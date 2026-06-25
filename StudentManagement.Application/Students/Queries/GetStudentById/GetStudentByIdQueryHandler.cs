using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudentById;

public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, Result<StudentDetailsReadDto>>
{
    private readonly IStudentReadRepository _studentReadRepository;
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetStudentByIdQueryHandler(
        IStudentReadRepository studentReadRepository,
        IEnrollmentReadRepository enrollmentReadRepository)
    {
        _studentReadRepository = studentReadRepository;
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<StudentDetailsReadDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (student is null)
            return Result<StudentDetailsReadDto>.Failure("Student not found.");

        var enrollments = await _enrollmentReadRepository.GetByStudentIdAsync(request.Id, cancellationToken);

        student.Enrollments = enrollments
            .OrderByDescending(x => x.RegisteredAt)
            .Select(x => new StudentEnrollmentSummaryDto
            {
                EnrollmentId = x.EnrollmentId,
                CourseId = x.CourseId,
                CourseCode = x.CourseCode,
                CourseTitle = x.CourseTitle,
                SemesterId = x.SemesterId,
                SemesterName = x.SemesterName,
                AcademicYear = x.AcademicYear,
                Status = x.Status,
                Grade = x.Grade,
                CourseCredits = x.CourseCredits,
                RegisteredAt = x.RegisteredAt
            })
            .ToList();

        var currentEnrollment = enrollments
            .Where(x => x.Status is "Registered" or "InProgress")
            .OrderByDescending(x => x.RegisteredAt)
            .FirstOrDefault();

        if (currentEnrollment is not null)
        {
            student.CurrentSemester = new StudentSemesterSummaryDto
            {
                SemesterId = currentEnrollment.SemesterId,
                SemesterName = currentEnrollment.SemesterName,
                AcademicYear = currentEnrollment.AcademicYear
            };
        }
        else
        {
            var latestEnrollment = enrollments
                .OrderByDescending(x => x.RegisteredAt)
                .FirstOrDefault();

            if (latestEnrollment is not null)
            {
                student.CurrentSemester = new StudentSemesterSummaryDto
                {
                    SemesterId = latestEnrollment.SemesterId,
                    SemesterName = latestEnrollment.SemesterName,
                    AcademicYear = latestEnrollment.AcademicYear
                };
            }
        }

        return Result<StudentDetailsReadDto>.Success(student);
    }
}