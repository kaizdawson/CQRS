using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Departments.Models;

namespace StudentManagement.Application.Departments.Queries.GetAllDepartments;

public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, IReadOnlyList<DepartmentReadDto>>
{
    private readonly IDepartmentReadRepository _departmentReadRepository;

    public GetAllDepartmentsQueryHandler(IDepartmentReadRepository departmentReadRepository)
    {
        _departmentReadRepository = departmentReadRepository;
    }

    public Task<IReadOnlyList<DepartmentReadDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        return _departmentReadRepository.GetAllAsync(cancellationToken);
    }
}