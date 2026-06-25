using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Students.Commands.UpdateStudent;

public record UpdateStudentCommand(
    Guid Id,
    string FullName,
    string Email,
    DateOnly DateOfBirth,
    Guid DepartmentId
) : IRequest<Result>;