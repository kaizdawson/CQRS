using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Courses;

public record CourseUpdatedEvent(
    Guid Id,
    string Title,
    int Credits,
    Guid DepartmentId,
    Guid SemesterId,
    decimal PassingScore,
    List<string> Prerequisites,
    List<CourseUpdatedGradeTemplateItem> GradeTemplates
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}

public record CourseUpdatedGradeTemplateItem(
    Guid Id,
    string ComponentCode,
    string ComponentName,
    decimal Weight,
    int DisplayOrder,
    bool IsRequired
);