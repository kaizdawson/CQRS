using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Students;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Student?> GetByStudentCodeAsync(string studentCode, CancellationToken cancellationToken)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.StudentCode == studentCode, cancellationToken);
    }

    public async Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public async Task<bool> ExistsByStudentCodeAsync(string studentCode, CancellationToken cancellationToken)
    {
        return await _context.Students.AnyAsync(x => x.StudentCode == studentCode, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Students.AnyAsync(x => x.Email == email, cancellationToken);
    }

    public async Task<bool> ExistsOtherByEmailAsync(Guid studentId, string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Students
            .AnyAsync(x => x.Id != studentId && x.Email == normalizedEmail, cancellationToken);
    }

    public async Task AddAsync(Student student, CancellationToken cancellationToken)
    {
        await _context.Students.AddAsync(student, cancellationToken);
    }

    public void Update(Student student)
    {
        _context.Students.Update(student);
    }
}