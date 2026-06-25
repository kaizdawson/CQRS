using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourses;

public record GetCoursesQuery(
    string? Keyword,
    string? Status,
    Guid? DepartmentId,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<PagedResult<CourseReadDto>>>;