using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Enrollments;

public record EnrollmentStartedEvent(
    Guid EnrollmentId,
    string Status
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}