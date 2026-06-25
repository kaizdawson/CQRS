using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Enrollments;

public record EnrollmentGradeRecordedEvent(
    Guid EnrollmentId,
    decimal FinalScore,
    string Status,
    List<EnrollmentGradeRecordedComponentItem> Components
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}

public record EnrollmentGradeRecordedComponentItem(
    Guid CourseGradeTemplateId,
    string ComponentCode,
    string ComponentName,
    decimal Weight,
    int DisplayOrder,
    bool IsRequired,
    decimal? Score,
    string? Description
);