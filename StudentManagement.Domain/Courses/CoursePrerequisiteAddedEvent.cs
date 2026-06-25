using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Courses;

public record CoursePrerequisiteAddedEvent(
    Guid CourseId,
    string Prerequisite
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}