using StudentManagement.Application.Enrollments.Models;
using StudentManagement.Application.Grades.Models;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface IEnrollmentReadRepository
{
    Task<EnrollmentReadDto?> GetByIdAsync(Guid enrollmentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EnrollmentReadDto>> GetByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EnrollmentReadDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EnrollmentReadDto>> GetByRoomIdAsync(
        Guid roomId,
        CancellationToken cancellationToken);

    Task<EnrollmentGradeTemplateDto?> GetGradeTemplateAsync(
    Guid enrollmentId,
    CancellationToken cancellationToken);
}