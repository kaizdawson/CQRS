using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Courses;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;

    public CourseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Courses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Course?> GetByCourseCodeAsync(string courseCode, CancellationToken cancellationToken)
    {
        return await _context.Courses.FirstOrDefaultAsync(x => x.CourseCode == courseCode, cancellationToken);
    }

    public async Task<Course?> GetWithPrerequisitesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Courses
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByCourseCodeAsync(string courseCode, CancellationToken cancellationToken)
    {
        return await _context.Courses.AnyAsync(x => x.CourseCode == courseCode, cancellationToken);
    }

    public async Task AddAsync(Course course, CancellationToken cancellationToken)
    {
        await _context.Courses.AddAsync(course, cancellationToken);
    }

    public void Update(Course course)
    {
        _context.Courses.Update(course);
    }

    public async Task<Course?> GetByIdWithGradeTemplatesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Courses
            .Include(x => x.GradeTemplates)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}