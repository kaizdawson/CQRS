using StudentManagement.Domain.Courses;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Course?> GetByCourseCodeAsync(string courseCode, CancellationToken cancellationToken);
    Task<Course?> GetWithPrerequisitesAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsByCourseCodeAsync(string courseCode, CancellationToken cancellationToken);
    Task AddAsync(Course course, CancellationToken cancellationToken);
    void Update(Course course);

    Task<Course?> GetByIdWithGradeTemplatesAsync(Guid id, CancellationToken cancellationToken);
}