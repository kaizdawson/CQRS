namespace StudentManagement.Application.Enrollments.Models;

public class EnrollmentReadDto
{
    public Guid EnrollmentId { get; set; }

    public Guid StudentId { get; set; }
    public string StudentCode { get; set; } = default!;
    public string StudentName { get; set; } = default!;
    public string Email { get; set; } = default!;

    public Guid CourseId { get; set; }
    public string CourseCode { get; set; } = default!;
    public string CourseTitle { get; set; } = default!;

    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;
    public string AcademicYear { get; set; } = default!;

    public string Status { get; set; } = default!;
    public decimal? Grade { get; set; }
    public int CourseCredits { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public RoomMiniDto Room { get; set; } = new();

    public List<EnrollmentGradeComponentReadDto> GradeComponents { get; set; } = [];
}

public class RoomMiniDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
}