using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Departments.Commands.UpdateDepartment;

public record UpdateDepartmentCommand(
    Guid Id,
    string Name,
    string HeadOfDepartment
) : IRequest<Result>;