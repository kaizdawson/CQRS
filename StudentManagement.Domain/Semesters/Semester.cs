using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Semesters;

public class Semester : BaseEntity
{
    public string Name { get; private set; } = default!;
    public int Year { get; private set; } = DateTime.UtcNow.Year;
    public int TermNumber { get; private set; } = 1;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsLocked { get; private set; }
    public string AcademicYear { get; private set; } = default!;

    private Semester()
    {
    }

    public Semester(string name, int year,
        int termNumber, DateTime startDate, DateTime endDate, string academicYear, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Semester name is required.");

        if (year < 2000 || year > 3000)
            throw new DomainException("Invalid year.");

        if (termNumber < 1 || termNumber > 4)
            throw new DomainException("Term number must be between 1 and 4.");

        if (endDate <= startDate)
            throw new DomainException("EndDate must be greater than StartDate.");

        Name = name.Trim();
        Year = year;
        TermNumber = termNumber;
        StartDate = startDate;
        EndDate = endDate;
        AcademicYear = academicYear?.Trim() ?? string.Empty;
        IsLocked = false;
        CreatedBy = createdBy?.Trim() ?? string.Empty;
    }

    public static Semester Create(
        string name,
        int year,
        int termNumber,
        DateTime startDate,
        DateTime endDate,
        string academicYear,
        string createdBy)
    {
        var semester = new Semester(
            name,
            year,
            termNumber,
            startDate,
            endDate,
            academicYear,
            createdBy);

        semester.AddDomainEvent(new SemesterCreatedEvent(
            semester.Id,
            semester.Name,
            semester.Year,
            semester.TermNumber,
            semester.StartDate,
            semester.EndDate,
            semester.IsLocked,
            semester.AcademicYear));

        return semester;
    }

    public void Update(
        string name,
        int year,
        int termNumber,
        DateTime startDate,
        DateTime endDate,
        string academicYear)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Semester name is required.");

        if (year < 2000 || year > 3000)
            throw new DomainException("Invalid year.");

        if (termNumber < 1 || termNumber > 4)
            throw new DomainException("Term number must be between 1 and 4.");

        if (endDate <= startDate)
            throw new DomainException("EndDate must be greater than StartDate.");

        Name = name.Trim();
        Year = year;
        TermNumber = termNumber;
        StartDate = startDate;
        EndDate = endDate;
        AcademicYear = academicYear?.Trim() ?? string.Empty;

        MarkUpdated();
    }

    public void Lock()
    {
        IsLocked = true;
        MarkUpdated();
    }

    public void Unlock()
    {
        IsLocked = false;
        MarkUpdated();
    }

}