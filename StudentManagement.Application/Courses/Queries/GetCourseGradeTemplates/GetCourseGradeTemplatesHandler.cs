using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourseGradeTemplates;

public class GetCourseGradeTemplatesQueryHandler
    : IRequestHandler<GetCourseGradeTemplatesQuery, Result<CourseGradeTemplatesDto>>
{
    private readonly ICourseReadRepository _courseReadRepository;

    public GetCourseGradeTemplatesQueryHandler(ICourseReadRepository courseReadRepository)
    {
        _courseReadRepository = courseReadRepository;
    }

    public async Task<Result<CourseGradeTemplatesDto>> Handle(
        GetCourseGradeTemplatesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _courseReadRepository
            .GetGradeTemplatesByCourseIdAsync(request.CourseId, cancellationToken);

        if (result is null)
            return Result<CourseGradeTemplatesDto>.Failure("Course not found.");

        return Result<CourseGradeTemplatesDto>.Success(result);
    }
}