using StudentManagement.Application.Departments.Models;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface IDepartmentReadRepository
{
    Task<IReadOnlyList<DepartmentReadDto>> GetAllAsync(CancellationToken cancellationToken);
}