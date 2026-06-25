using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Enrollments;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _context;

    public EnrollmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Enrollment?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Enrollments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Enrollment?> GetWithGradeAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Include(x => x.Student)
            .Include(x => x.Course)
                .ThenInclude(x => x.GradeTemplates)
            .Include(x => x.Semester)
            .Include(x => x.Room)
            .Include(x => x.Grade)
                .ThenInclude(x => x.Components)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid studentId, Guid courseId, Guid semesterId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments.AnyAsync(
            x => x.StudentId == studentId
                 && x.CourseId == courseId
                 && x.SemesterId == semesterId
                 && x.Status != "Dropped",
            cancellationToken);
    }

    public async Task<List<Guid>> GetCompletedCourseIdsAsync(Guid studentId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.StudentId == studentId &&
                        x.Status == "Completed" &&
                        x.Grade != null &&
                        x.Grade.FinalScore >= 5.0m)
            .Select(x => x.CourseId)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetSemesterCreditsAsync(Guid studentId, Guid semesterId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.StudentId == studentId &&
                        x.SemesterId == semesterId &&
                        x.Status != "Dropped")
            .Join(
                _context.Courses,
                e => e.CourseId,
                c => c.Id,
                (e, c) => c.Credits)
            .SumAsync(c => (int?)c, cancellationToken) ?? 0;
    }

    public async Task<int> GetEnrollmentCountByRoomAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments.CountAsync(
            x => x.RoomId == roomId && x.Status != "Dropped",
            cancellationToken);
    }

    public async Task<bool> HasAnyByStudentAsync(Guid studentId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments.AnyAsync(x => x.StudentId == studentId, cancellationToken);
    }

    public async Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken)
    {
        await _context.Enrollments.AddAsync(enrollment, cancellationToken);
    }

    public void Update(Enrollment enrollment)
    {
        _context.Enrollments.Update(enrollment);
    }

    public async Task<List<Enrollment>> GetStudentEnrollmentsWithDetailsAsync(
        Guid studentId,
        CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.StudentId == studentId)
            .Include(x => x.Course)
            .Include(x => x.Semester)
            .Include(x => x.Room)
            .Include(x => x.Grade)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Enrollment>> GetCourseEnrollmentsWithDetailsAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.CourseId == courseId)
            .Include(x => x.Student)
            .Include(x => x.Semester)
            .Include(x => x.Room)
            .Include(x => x.Grade)
            .OrderByDescending(x => x.RegisteredAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<string>> GetCompletedCourseCodesAsync(
        Guid studentId,
        CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.StudentId == studentId && x.Status == "Completed")
            .Include(x => x.Course)
            .Select(x => x.Course.CourseCode)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Enrollment>> GetRegisteredByRoomIdAsync(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Where(x => x.RoomId == roomId && x.Status == "Registered")
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasAnyByRoomAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .AnyAsync(x => x.RoomId == roomId, cancellationToken);
    }

    public async Task<List<Enrollment>> GetRoomEnrollmentsWithGradeComponentsAsync(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Include(x => x.Student)
            .Include(x => x.Course)
                .ThenInclude(x => x.GradeTemplates)
            .Include(x => x.Grade)
                .ThenInclude(x => x.Components)
            .Where(x => x.RoomId == roomId)
            .OrderBy(x => x.Student.StudentCode)
            .ToListAsync(cancellationToken);
    }
}