using StudentManagement.Domain.Departments;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface IDepartmentRepository
{
    Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken);
    Task AddAsync(Department department, CancellationToken cancellationToken);
    void Update(Department department);
    void Remove(Department department);

    Task<bool> HasAnyStudentAsync(Guid departmentId, CancellationToken cancellationToken);
    Task<bool> HasAnyActiveCourseAsync(Guid departmentId, CancellationToken cancellationToken);
}