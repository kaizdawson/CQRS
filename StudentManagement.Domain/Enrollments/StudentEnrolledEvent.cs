using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Enrollments;

public record StudentEnrolledEvent(
    Guid EnrollmentId,
    Guid StudentId,
    string StudentCode,
    string StudentFullName,
    string StudentEmail,
    Guid CourseId,
    Guid RoomId,
    string RoomName,
    string CourseCode,
    string CourseTitle,
    int CourseCredits,
    Guid SemesterId,
    string SemesterName,
    string AcademicYear,
    string Status,
    DateTime RegisteredAt
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}