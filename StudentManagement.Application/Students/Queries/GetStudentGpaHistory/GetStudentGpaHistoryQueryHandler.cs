using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudentGpaHistory;

public class GetStudentGpaHistoryQueryHandler
    : IRequestHandler<GetStudentGpaHistoryQuery, Result<List<StudentGpaHistoryDto>>>
{
    private readonly IStudentReadRepository _studentReadRepository;
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetStudentGpaHistoryQueryHandler(
        IStudentReadRepository studentReadRepository,
        IEnrollmentReadRepository enrollmentReadRepository)
    {
        _studentReadRepository = studentReadRepository;
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<List<StudentGpaHistoryDto>>> Handle(
        GetStudentGpaHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var student = await _studentReadRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Result<List<StudentGpaHistoryDto>>.Failure("Student not found.");

        var enrollments = await _enrollmentReadRepository
            .GetByStudentIdAsync(request.StudentId, cancellationToken);

        var result = enrollments
            .Where(e => e.Status == "Completed" && e.Grade.HasValue)
            .GroupBy(e => new
            {
                e.SemesterId,
                e.SemesterName
            })
            .Select(g =>
            {
                var totalCredits = g.Sum(x => x.CourseCredits);
                var totalWeightedScore = g.Sum(x => x.Grade!.Value * x.CourseCredits);
                var gpa = totalCredits == 0 ? 0 : totalWeightedScore / totalCredits;

                return new StudentGpaHistoryDto
                {
                    SemesterId = g.Key.SemesterId,
                    SemesterName = g.Key.SemesterName,
                    TotalCredits = totalCredits,
                    GPA = Math.Round(gpa, 2)
                };
            })
            .OrderBy(x => x.SemesterName)
            .ToList();

        return Result<List<StudentGpaHistoryDto>>.Success(result);
    }
}