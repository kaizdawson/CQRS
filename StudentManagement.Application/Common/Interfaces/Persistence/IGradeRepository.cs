using StudentManagement.Domain.Grades;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface IGradeRepository
{
    Task<Grade?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Grade?> GetByEnrollmentIdAsync(Guid enrollmentId, CancellationToken cancellationToken);
    Task AddAsync(Grade grade, CancellationToken cancellationToken);
    void Update(Grade grade);
}