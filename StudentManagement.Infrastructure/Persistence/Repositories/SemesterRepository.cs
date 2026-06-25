using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Semesters;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class SemesterRepository : ISemesterRepository
{
    private readonly AppDbContext _context;

    public SemesterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Semester?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Semesters
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<Semester>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Semesters
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.TermNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Semester semester, CancellationToken cancellationToken)
    {
        await _context.Semesters.AddAsync(semester, cancellationToken);
    }

    public void Update(Semester semester)
    {
        _context.Semesters.Update(semester);
    }
}