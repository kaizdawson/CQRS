using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Enrollments;

public record EnrollmentDroppedEvent(
    Guid EnrollmentId,
    Guid StudentId,
    Guid CourseId,
    Guid SemesterId
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}