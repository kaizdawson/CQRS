using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Courses.Commands.CreateCourse;

public record CreateCourseCommand(
    string CourseCode,
    string Title,
    int Credits,
    Guid DepartmentId,
    Guid SemesterId,
    List<string> Prerequisites,
    List<CreateCourseGradeTemplateItem> GradeTemplates
) : IRequest<Result<Guid>>;

public record CreateCourseGradeTemplateItem(
    string ComponentName,
    decimal Weight
);