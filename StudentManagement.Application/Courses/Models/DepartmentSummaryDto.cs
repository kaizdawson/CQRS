namespace StudentManagement.Application.Courses.Models;

public class DepartmentSummaryDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}