using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Courses.Commands.UpdateCourse;

public record UpdateCourseCommand(
    Guid Id,
    string Title,
    int Credits,
    Guid DepartmentId,
    Guid SemesterId,
    List<string> Prerequisites,
    List<UpdateCourseGradeTemplateItem> GradeTemplates
) : IRequest<Result>;

public record UpdateCourseGradeTemplateItem(
    string ComponentName,
    decimal Weight
);