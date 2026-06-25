using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Departments.Models;
using StudentManagement.Infrastructure.ReadStore;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class DepartmentReadRepository : IDepartmentReadRepository
{
    private readonly MongoReadDbContext _mongoContext;

    public DepartmentReadRepository(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<IReadOnlyList<DepartmentReadDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var departments = await _mongoContext.Departments
            .Find(_ => true)
            .SortBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return departments.Select(x => new DepartmentReadDto
        {
            Id = x.Id,
            Code = x.Code,
            Name = x.Name,
            CourseCount = x.CourseCount,
            StudentCount = x.StudentCount,
            UpdatedAt = x.UpdatedAt,
            HeadOfDepartment = x.HeadOfDepartment
        }).ToList();
    }
}