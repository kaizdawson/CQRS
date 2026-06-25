using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Students;

public record StudentCreatedEvent(
    Guid Id,
    string StudentCode,
    string FullName,
    string Email,
    string Status,
    decimal GPA,
    Guid DepartmentId,
    string DepartmentCode,
    string DepartmentName
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}