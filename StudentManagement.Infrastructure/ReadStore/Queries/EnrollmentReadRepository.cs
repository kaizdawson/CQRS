using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Enrollments.Models;
using StudentManagement.Application.Grades.Models;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class EnrollmentReadRepository : IEnrollmentReadRepository
{
    private readonly MongoReadDbContext _context;

    public EnrollmentReadRepository(MongoReadDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentReadDto?> GetByIdAsync(Guid enrollmentId, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Find(x => x.Id == enrollmentId)
            .FirstOrDefaultAsync(cancellationToken);

        return enrollment is null ? null : MapToDto(enrollment);
    }

    public async Task<IReadOnlyList<EnrollmentReadDto>> GetByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken)
    {
        var enrollments = await _context.Enrollments
            .Find(x => x.StudentId == studentId)
            .SortByDescending(x => x.RegisteredAt)
            .ToListAsync(cancellationToken);

        return enrollments.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<EnrollmentReadDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken)
    {
        var enrollments = await _context.Enrollments
            .Find(x => x.CourseId == courseId)
            .SortByDescending(x => x.RegisteredAt)
            .ToListAsync(cancellationToken);

        return enrollments.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<EnrollmentReadDto>> GetByRoomIdAsync(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        var enrollments = await _context.Enrollments
            .Find(x => x.Room.Id == roomId)
            .SortByDescending(x => x.RegisteredAt)
            .ToListAsync(cancellationToken);

        return enrollments.Select(MapToDto).ToList();
    }

    private static EnrollmentReadDto MapToDto(EnrollmentReadModel x)
    {
        return new EnrollmentReadDto
        {
            EnrollmentId = x.Id,
            StudentId = x.StudentId,
            StudentCode = x.Student.StudentCode,
            StudentName = x.Student.FullName,
            Email=x.Student.Email,
            CourseId = x.CourseId,
            CourseCode = x.Course.CourseCode,
            CourseTitle = x.Course.Title,
            SemesterId = x.SemesterId,
            SemesterName = x.Semester.Name,
            AcademicYear = x.Semester.AcademicYear,
            Status = x.Status,
            Grade = x.Grade,
            CourseCredits = x.CourseCredits,
            RegisteredAt = x.RegisteredAt,
            UpdatedAt = x.UpdatedAt,
            Room = new RoomMiniDto
            {
                Id = x.Room.Id,
                Name = x.Room.Name
            },
            GradeComponents = x.GradeComponents
            .OrderBy(g => g.DisplayOrder)
            .ThenBy(g => g.ComponentCode)
            .Select(g => new EnrollmentGradeComponentReadDto
            {
                CourseGradeTemplateId = g.CourseGradeTemplateId,
                ComponentCode = g.ComponentCode,
                ComponentName = g.ComponentName,
                Weight = g.Weight,
                DisplayOrder = g.DisplayOrder,
                IsRequired = g.IsRequired,
                Score = g.Score,
                Description = g.Description
            })
            .ToList()
        };

    }

    public async Task<EnrollmentGradeTemplateDto?> GetGradeTemplateAsync(
    Guid enrollmentId,
    CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Find(x => x.Id == enrollmentId)
            .FirstOrDefaultAsync(cancellationToken);

        if (enrollment is null)
            return null;

        var components = enrollment.GradeComponents
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new EnrollmentGradeComponentDto
            {
                CourseGradeTemplateId = x.CourseGradeTemplateId,
                ComponentCode = x.ComponentCode,
                ComponentName = x.ComponentName,
                Weight = x.Weight,
                Score = x.Score,
                Description = x.Description 
            })
            .ToList();

        return new EnrollmentGradeTemplateDto
        {
            EnrollmentId = enrollment.Id,
            StudentName = enrollment.Student.FullName,
            Components = components
        };
    }
}