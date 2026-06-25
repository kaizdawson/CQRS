using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourses;

public class GetCoursesQueryHandler
    : IRequestHandler<GetCoursesQuery, Result<PagedResult<CourseReadDto>>>
{
    private readonly ICourseReadRepository _courseReadRepository;

    public GetCoursesQueryHandler(ICourseReadRepository courseReadRepository)
    {
        _courseReadRepository = courseReadRepository;
    }

    public async Task<Result<PagedResult<CourseReadDto>>> Handle(
        GetCoursesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _courseReadRepository.GetPagedAsync(
            request.Keyword,
            request.Status,
            request.DepartmentId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return Result<PagedResult<CourseReadDto>>.Success(result);
    }
}