using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Enrollments.Commands.EnrollStudent;

public record EnrollStudentCommand(
    Guid StudentId,
    Guid CourseId
) : IRequest<Result<Guid>>;