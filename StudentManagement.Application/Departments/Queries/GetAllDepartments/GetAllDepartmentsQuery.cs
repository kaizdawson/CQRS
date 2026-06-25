using MediatR;
using StudentManagement.Application.Departments.Models;

namespace StudentManagement.Application.Departments.Queries.GetAllDepartments;

public record GetAllDepartmentsQuery : IRequest<IReadOnlyList<DepartmentReadDto>>;