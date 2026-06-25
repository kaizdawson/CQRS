using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Grades;

public record GradeRecordedEvent(
    Guid GradeId,
    Guid EnrollmentId,
    decimal Score
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}