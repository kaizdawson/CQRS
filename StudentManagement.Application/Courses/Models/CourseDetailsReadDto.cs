namespace StudentManagement.Application.Courses.Models;

public class CourseDetailsReadDto
{
    public Guid Id { get; set; }
    public string CourseCode { get; set; } = default!;
    public string Title { get; set; } = default!;
    public int Credits { get; set; }
    public string Status { get; set; } = default!;
    public decimal PassingScore { get; set; }
    public DateTime UpdatedAt { get; set; }

    public DepartmentSummaryDto Department { get; set; } = new();
    public List<string> Prerequisites { get; set; } = [];
    public List<CourseGradeTemplateDetailsDto> GradeTemplates { get; set; } = [];
}

public class CourseGradeTemplateDetailsDto
{
    public Guid Id { get; set; }
    public string ComponentCode { get; set; } = default!;
    public string ComponentName { get; set; } = default!;
    public decimal Weight { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; }
}