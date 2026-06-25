using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Departments.Commands.DeleteDepartment;

public record DeleteDepartmentCommand(Guid Id) : IRequest<Result>;