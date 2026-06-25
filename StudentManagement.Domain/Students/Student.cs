using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Students;

public class Student : BaseEntity
{
    public string StudentCode { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public string Status { get; private set; } = "Active";
    public Guid DepartmentId { get; private set; }
    public decimal GPA { get; private set; }

    private Student()
    {
    }

    public static Student Create(
        string studentCode,
        string fullName,
        string email,
        DateOnly dateOfBirth,
        Guid departmentId,
        string departmentCode,
        string departmentName,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(studentCode))
            throw new DomainException("Student code is required.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(studentCode, @"^SV\d{4}-\d{5}$"))
            throw new DomainException("Student code must be in format SVYYYY-XXXXX (e.g., SV2003-00001).");

        var student = new Student
        {
            StudentCode = studentCode.Trim().ToUpperInvariant(),
            GPA = 0m,
            Status = "Active",
            CreatedBy = createdBy?.Trim() ?? string.Empty
        };

        student.SetProfile(fullName, email, dateOfBirth, departmentId);

        student.AddDomainEvent(new StudentCreatedEvent(
            student.Id,
            student.StudentCode,
            student.FullName,
            student.Email,
            student.Status,
            student.GPA,
            student.DepartmentId,
            departmentCode,
            departmentName));

        return student;
    }

    public void UpdateProfile(string fullName, string email, DateOnly dateOfBirth, Guid departmentId)
    {
        SetProfile(fullName, email, dateOfBirth, departmentId);
        MarkUpdated();

        AddDomainEvent(new StudentUpdatedEvent(
            Id,
            FullName,
            Email,
            DateOfBirth,
            DepartmentId));
    }

    public void ChangeStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new DomainException("Student status is required.");

        var normalizedStatus = status.Trim();

        var validStatuses = new[] { "Active", "Suspended", "Graduated", "Expelled" };
        if (!validStatuses.Contains(normalizedStatus, StringComparer.OrdinalIgnoreCase))
            throw new DomainException("Invalid student status.");

        Status = validStatuses.First(x => x.Equals(normalizedStatus, StringComparison.OrdinalIgnoreCase));
        MarkUpdated();

        AddDomainEvent(new StudentStatusChangedEvent(Id, Status));
    }

    private void SetProfile(string fullName, string email, DateOnly dateOfBirth, Guid departmentId)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new DomainException("Email is not valid.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        if (GetAge(dateOfBirth) < 15)
            throw new DomainException("Student must be at least 15 years old.");

        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        DateOfBirth = dateOfBirth;
        DepartmentId = departmentId;
    }

    private static int GetAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
            age--;

        return age;
    }

    public void UpdateGpa(decimal gpa)
    {
        if (gpa < 0)
            throw new DomainException("GPA cannot be negative.");

        GPA = decimal.Round(gpa, 2, MidpointRounding.AwayFromZero);
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new StudentGpaUpdatedEvent(Id, GPA));
    }
}