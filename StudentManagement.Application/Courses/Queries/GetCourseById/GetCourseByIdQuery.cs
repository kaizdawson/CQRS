using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Courses.Queries.GetCourseById;

public record GetCourseByIdQuery(Guid Id) : IRequest<Result<CourseDetailsReadDto>>;