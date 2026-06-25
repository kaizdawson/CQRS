using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Semesters;

public record SemesterUnlockedEvent(Guid Id) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}