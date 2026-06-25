namespace StudentManagement.Application.Grades.Models;

public class EnrollmentGradeTemplateDto
{
    public Guid EnrollmentId { get; set; }
    public string StudentName { get; set; } = default!;

    public List<EnrollmentGradeComponentDto> Components { get; set; } = [];
}

public class EnrollmentGradeComponentDto
{
    public Guid CourseGradeTemplateId { get; set; }
    public string ComponentCode { get; set; } = default!;
    public string ComponentName { get; set; } = default!;
    public decimal Weight { get; set; }

    public decimal? Score { get; set; } 
    public string? Description { get; set; }
}