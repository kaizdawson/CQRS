namespace StudentManagement.Application.Students.Models;

public class StudentDetailsReadDto
{
    public Guid Id { get; set; }
    public string StudentCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Status { get; set; } = default!;
    public decimal GPA { get; set; }
    public DepartmentSummaryDto Department { get; set; } = new();
    public int EnrollmentCount { get; set; }
    public DateTime UpdatedAt { get; set; }

    public StudentSemesterSummaryDto? CurrentSemester { get; set; }
    public List<StudentEnrollmentSummaryDto> Enrollments { get; set; } = [];
}

public class StudentReadDto
{
    public Guid Id { get; set; }
    public string StudentCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Status { get; set; } = default!;
}

public class DepartmentSummaryDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public class StudentSemesterSummaryDto
{
    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;
    public string AcademicYear { get; set; } = default!;
}

public class StudentEnrollmentSummaryDto
{
    public Guid EnrollmentId { get; set; }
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
}