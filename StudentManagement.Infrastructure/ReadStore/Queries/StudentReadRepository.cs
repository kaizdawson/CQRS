using MongoDB.Bson;
using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;
using StudentManagement.Infrastructure.ReadStore.Models;
using System.Diagnostics;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class StudentReadRepository : IStudentReadRepository
{
    private readonly MongoReadDbContext _mongoContext;

    public StudentReadRepository(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<StudentDetailsReadDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var student = await _mongoContext.Students
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        return student is null ? null : Map(student);
    }

    public async Task<PagedResult<StudentReadDto>> GetPagedAsync(
        string? keyword,
        string? status,
        Guid? departmentId,
        decimal? minGpa,
        decimal? maxGpa,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var filter = Builders<StudentReadModel>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            filter &= Builders<StudentReadModel>.Filter.Or(
                Builders<StudentReadModel>.Filter.Regex(x => x.FullName, new BsonRegularExpression(keyword, "i")),
                Builders<StudentReadModel>.Filter.Regex(x => x.StudentCode, new BsonRegularExpression(keyword, "i")),
                Builders<StudentReadModel>.Filter.Regex(x => x.Email, new BsonRegularExpression(keyword, "i")));
        }

        if (!string.IsNullOrWhiteSpace(status))
            filter &= Builders<StudentReadModel>.Filter.Eq(x => x.Status, status);

        if (departmentId.HasValue)
            filter &= Builders<StudentReadModel>.Filter.Eq(x => x.Department.Id, departmentId.Value);

        if (minGpa.HasValue)
            filter &= Builders<StudentReadModel>.Filter.Gte(x => x.GPA, minGpa.Value);

        if (maxGpa.HasValue)
            filter &= Builders<StudentReadModel>.Filter.Lte(x => x.GPA, maxGpa.Value);

        var total = await _mongoContext.Students.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await _mongoContext.Students
            .Find(filter)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<StudentReadDto>(
            items.Select(MapList).ToList(),
            total,
            page,
            pageSize);
    }

    private static StudentReadDto MapList(StudentReadModel x)
    {
        return new StudentReadDto
        {
            Id = x.Id,
            StudentCode = x.StudentCode,
            FullName = x.FullName,
            Email = x.Email,
            Status = x.Status
        };
    }
    private static StudentDetailsReadDto Map(StudentReadModel x)
    {
        return new StudentDetailsReadDto
        {
            Id = x.Id,
            StudentCode = x.StudentCode,
            FullName = x.FullName,
            Email = x.Email,
            Status = x.Status,
            GPA = x.GPA,
            EnrollmentCount = x.EnrollmentCount,
            UpdatedAt = x.UpdatedAt,
            Department = new DepartmentSummaryDto
            {
                Id = x.Department.Id,
                Code = x.Department.Code,
                Name = x.Department.Name
            }
        };
    }
}