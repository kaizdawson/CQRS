using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Departments;

public record DepartmentDeletedEvent(Guid Id) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}