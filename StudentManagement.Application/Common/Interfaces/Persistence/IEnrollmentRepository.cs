using StudentManagement.Domain.Enrollments;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface IEnrollmentRepository
{
    Task<Enrollment?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Enrollment?> GetWithGradeAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid studentId, Guid courseId, Guid semesterId, CancellationToken cancellationToken);

    Task<List<Guid>> GetCompletedCourseIdsAsync(Guid studentId, CancellationToken cancellationToken);
    Task<int> GetSemesterCreditsAsync(Guid studentId, Guid semesterId, CancellationToken cancellationToken);

    Task<int> GetEnrollmentCountByRoomAsync(Guid roomId, CancellationToken cancellationToken);

    Task<bool> HasAnyByStudentAsync(Guid studentId, CancellationToken cancellationToken);
    Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken);
    void Update(Enrollment enrollment);

    Task<List<Enrollment>> GetStudentEnrollmentsWithDetailsAsync(
        Guid studentId,
        CancellationToken cancellationToken);

    Task<List<Enrollment>> GetCourseEnrollmentsWithDetailsAsync(
        Guid courseId,
        CancellationToken cancellationToken);

    Task<List<string>> GetCompletedCourseCodesAsync(
        Guid studentId,
        CancellationToken cancellationToken);

    Task<List<Enrollment>> GetRegisteredByRoomIdAsync(
        Guid roomId,
        CancellationToken cancellationToken);

    Task<bool> HasAnyByRoomAsync(
        Guid roomId,
        CancellationToken cancellationToken);

    Task<List<Enrollment>> GetRoomEnrollmentsWithGradeComponentsAsync(
        Guid roomId,
        CancellationToken cancellationToken);
}