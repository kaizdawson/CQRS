namespace StudentManagement.Application.Courses.Models;

public class CourseEnrollmentDto
{
    public Guid EnrollmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;
    public string Status { get; set; } = default!;
    public DateTime RegisteredAt { get; set; }
    public decimal? Grade { get; set; }
}