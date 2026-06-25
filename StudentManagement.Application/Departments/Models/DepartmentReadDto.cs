namespace StudentManagement.Application.Departments.Models;

public class DepartmentReadDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int StudentCount { get; set; }
    public int CourseCount { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string HeadOfDepartment { get; set; } = default!;


}