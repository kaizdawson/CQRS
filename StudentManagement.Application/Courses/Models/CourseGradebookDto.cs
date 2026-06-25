namespace StudentManagement.Application.Courses.Models;

public class CourseGradebookDto
{
    public Guid CourseId { get; set; }
    public string CourseCode { get; set; } = default!;
    public string CourseTitle { get; set; } = default!;

    public List<CourseGradebookTemplateDto> Templates { get; set; } = [];
    public List<CourseGradebookStudentRowDto> Students { get; set; } = [];
}

public class CourseGradebookTemplateDto
{
    public Guid Id { get; set; }
    public string ComponentCode { get; set; } = default!;
    public string ComponentName { get; set; } = default!;
    public decimal Weight { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; }
}

public class CourseGradebookStudentRowDto
{
    public Guid EnrollmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentCode { get; set; } = default!;
    public string StudentName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Status { get; set; } = default!;
    public decimal? FinalScore { get; set; }
    public bool IsFinalized { get; set; }
    public List<CourseGradebookCellDto> Scores { get; set; } = [];
}

public class CourseGradebookCellDto
{
    public Guid CourseGradeTemplateId { get; set; }
    public decimal? Score { get; set; }
}