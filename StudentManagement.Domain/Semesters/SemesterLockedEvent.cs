using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Semesters;

public record SemesterLockedEvent(Guid Id) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}