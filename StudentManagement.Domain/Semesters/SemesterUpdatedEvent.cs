using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Semesters;

public record SemesterUpdatedEvent(
    Guid Id,
    string Name,
    int Year,
    int TermNumber,
    DateTime StartDate,
    DateTime EndDate,
    bool IsLocked,
    string AcademicYear
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}