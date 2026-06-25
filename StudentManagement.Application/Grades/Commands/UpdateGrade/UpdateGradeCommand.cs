using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Grades.Commands.UpdateGrade;

public record UpdateGradeCommand(
    Guid EnrollmentId,
    Guid CourseGradeTemplateId,
    decimal Score,
    string? Description
) : IRequest<Result>;