namespace StudentManagement.Infrastructure.ReadStore.Models;

public class SemesterReadModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public int Year { get; set; }
    public int TermNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsLocked { get; set; }
    public string AcademicYear { get; set; } = default!;
    public DateTime UpdatedAt { get; set; }
}