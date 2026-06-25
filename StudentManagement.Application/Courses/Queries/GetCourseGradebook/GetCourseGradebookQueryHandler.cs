using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourseGradebook;

public class GetCourseGradebookQueryHandler
    : IRequestHandler<GetCourseGradebookQuery, Result<CourseGradebookDto>>
{
    private readonly ICourseReadRepository _courseReadRepository;

    public GetCourseGradebookQueryHandler(ICourseReadRepository courseReadRepository)
    {
        _courseReadRepository = courseReadRepository;
    }

    public async Task<Result<CourseGradebookDto>> Handle(
        GetCourseGradebookQuery request,
        CancellationToken cancellationToken)
    {
        var gradebook = await _courseReadRepository.GetGradebookByCourseIdAsync(
            request.CourseId,
            cancellationToken);

        if (gradebook is null)
            return Result<CourseGradebookDto>.Failure("Course gradebook not found.");

        return Result<CourseGradebookDto>.Success(gradebook);
    }
}