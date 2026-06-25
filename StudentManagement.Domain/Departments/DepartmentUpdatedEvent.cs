using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Departments;

public record DepartmentUpdatedEvent(
    Guid Id,
    string Name,
    string HeadOfDepartment
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}