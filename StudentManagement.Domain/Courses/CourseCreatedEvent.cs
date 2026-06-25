using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Courses;

public record CourseCreatedEvent(
    Guid Id,
    string CourseCode,
    string Title,
    int Credits,
    string Status,
    Guid DepartmentId,
    Guid SemesterId,
    decimal PassingScore,
    List<string> Prerequisites,
    List<CourseCreatedGradeTemplateItem> GradeTemplates
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}


public record CourseCreatedGradeTemplateItem(
    Guid Id,
    string ComponentCode,
    string ComponentName,
    decimal Weight,
    int DisplayOrder,
    bool IsRequired
);