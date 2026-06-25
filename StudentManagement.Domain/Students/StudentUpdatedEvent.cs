using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Students;

public record StudentUpdatedEvent(
    Guid Id,
    string FullName,
    string Email,
    DateOnly DateOfBirth,
    Guid DepartmentId
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}