using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourseById;

public class GetCourseByIdQueryHandler
    : IRequestHandler<GetCourseByIdQuery, Result<CourseDetailsReadDto>>
{
    private readonly ICourseReadRepository _courseReadRepository;

    public GetCourseByIdQueryHandler(ICourseReadRepository courseReadRepository)
    {
        _courseReadRepository = courseReadRepository;
    }

    public async Task<Result<CourseDetailsReadDto>> Handle(
        GetCourseByIdQuery request,
        CancellationToken cancellationToken)
    {
        var course = await _courseReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
            return Result<CourseDetailsReadDto>.Failure("Course not found.");

        return Result<CourseDetailsReadDto>.Success(course);
    }
}