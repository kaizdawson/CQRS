using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Departments;

public record DepartmentCreatedEvent(
    Guid Id,
    string Code,
    string Name,
    string HeadOfDepartment
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}