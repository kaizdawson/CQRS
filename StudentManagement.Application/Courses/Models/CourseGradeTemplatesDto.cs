namespace StudentManagement.Application.Courses.Models;

public class CourseGradeTemplatesDto
{
    public Guid CourseId { get; set; }
    public string CourseCode { get; set; } = default!;
    public string CourseTitle { get; set; } = default!;
    public List<CourseGradeTemplateDetailsDto> GradeTemplates { get; set; } = [];
}