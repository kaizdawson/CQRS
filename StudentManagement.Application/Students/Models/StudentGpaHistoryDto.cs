namespace StudentManagement.Application.Students.Models;

public class StudentGpaHistoryDto
{
    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;
    public int TotalCredits { get; set; }
    public decimal GPA { get; set; }
}