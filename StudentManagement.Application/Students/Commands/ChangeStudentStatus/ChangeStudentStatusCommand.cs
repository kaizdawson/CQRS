using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Students.Commands.ChangeStudentStatus;

public record ChangeStudentStatusCommand(
    Guid Id,
    string Status
) : IRequest<Result>;