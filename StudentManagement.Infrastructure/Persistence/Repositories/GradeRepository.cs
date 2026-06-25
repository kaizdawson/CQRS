using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Grades;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly AppDbContext _context;

    public GradeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Grade?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Grades.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Grade?> GetByEnrollmentIdAsync(Guid enrollmentId, CancellationToken cancellationToken)
    {
        return await _context.Grades.FirstOrDefaultAsync(x => x.EnrollmentId == enrollmentId, cancellationToken);
    }

    public async Task AddAsync(Grade grade, CancellationToken cancellationToken)
    {
        await _context.Grades.AddAsync(grade, cancellationToken);
    }

    public void Update(Grade grade)
    {
        _context.Grades.Update(grade);
    }
}