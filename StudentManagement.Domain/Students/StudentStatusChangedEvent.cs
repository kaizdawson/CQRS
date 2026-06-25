using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Students;

public record StudentStatusChangedEvent(
    Guid Id,
    string Status
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}