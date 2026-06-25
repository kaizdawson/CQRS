using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Grades.Commands.RecordGrade;

public record RecordGradeCommand(
    Guid EnrollmentId,
    Guid CourseGradeTemplateId,
    decimal Score,
    string? Description
) : IRequest<Result<Guid>>;