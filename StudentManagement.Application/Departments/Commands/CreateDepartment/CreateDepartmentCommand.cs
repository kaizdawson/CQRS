using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Departments.Commands.CreateDepartment;

public record CreateDepartmentCommand(
    string Code,
    string Name,
    string HeadOfDepartment
) : IRequest<Result<Guid>>;