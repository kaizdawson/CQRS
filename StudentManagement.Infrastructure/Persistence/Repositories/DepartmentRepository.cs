using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Departments;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;

    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Departments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return await _context.Departments.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return await _context.Departments.AnyAsync(x => x.Code == code, cancellationToken);
    }

    public async Task AddAsync(Department department, CancellationToken cancellationToken)
    {
        await _context.Departments.AddAsync(department, cancellationToken);
    }

    public void Update(Department department)
    {
        _context.Departments.Update(department);
    }

    public void Remove(Department department)
    {
        _context.Departments.Remove(department);
    }

    public async Task<bool> HasAnyStudentAsync(Guid departmentId, CancellationToken cancellationToken)
    {
        return await _context.Students.AnyAsync(x => x.DepartmentId == departmentId, cancellationToken);
    }

    public async Task<bool> HasAnyActiveCourseAsync(Guid departmentId, CancellationToken cancellationToken)
    {
        return await _context.Courses.AnyAsync(
            x => x.DepartmentId == departmentId && x.Status == "Active",
            cancellationToken);
    }
}