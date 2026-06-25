using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Semesters.Models;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class SemesterReadRepository : ISemesterReadRepository
{
    private readonly MongoReadDbContext _mongoContext;

    public SemesterReadRepository(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<SemesterDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var semester = await _mongoContext.Semesters
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (semester is null)
            return null;

        return new SemesterDto
        {
            Id = semester.Id,
            Name = semester.Name,
            Year = semester.Year,
            TermNumber = semester.TermNumber,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate,
            IsLocked = semester.IsLocked,
            AcademicYear = semester.AcademicYear
        };
    }

    public async Task<List<SemesterDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await _mongoContext.Semesters
            .Find(Builders<SemesterReadModel>.Filter.Empty)
            .SortBy(x => x.Year)
            .ThenBy(x => x.TermNumber)
            .ToListAsync(cancellationToken);

        return items.Select(semester => new SemesterDto
        {
            Id = semester.Id,
            Name = semester.Name,
            Year = semester.Year,
            TermNumber = semester.TermNumber,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate,
            IsLocked = semester.IsLocked,
            AcademicYear = semester.AcademicYear
        }).ToList();
    }
}