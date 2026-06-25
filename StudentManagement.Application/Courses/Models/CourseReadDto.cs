namespace StudentManagement.Application.Courses.Models;

public class CourseReadDto
{
    public Guid Id { get; set; }
    public string CourseCode { get; set; } = default!;
    public string Title { get; set; } = default!;
    public int Credits { get; set; }
    public string Status { get; set; } = default!;
}