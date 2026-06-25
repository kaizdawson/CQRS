using StudentManagement.Domain.Common;
using StudentManagement.Domain.CourseGradeTemplates;
using StudentManagement.Domain.Semesters;

namespace StudentManagement.Domain.Courses;

public class Course : BaseEntity
{
    public string CourseCode { get; private set; } = default!;
    public string Title { get; private set; } = default!;
    public int Credits { get; private set; }
    public string Status { get; private set; } = "Active";

    public Guid SemesterId { get; private set; }
    public Guid DepartmentId { get; private set; }

    
    public decimal PassingScore { get; private set; } = 5.0m;

    public List<string> Prerequisites { get; private set; } = new();

    public ICollection<CourseGradeTemplate> GradeTemplates { get; private set; } = new List<CourseGradeTemplate>();

    public Semester Semester { get; private set; } = default!;
    private Course()
    {
    }

    public static Course Create(
        string courseCode,
        string title,
        int credits,
        Guid departmentId,
        Guid semesterId,
        List<string> prerequisites,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(courseCode))
            throw new DomainException("Course code is required.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(courseCode, @"^[A-Z]{2,4}\d{3}$"))
            throw new DomainException("Course code must be in format DEPT123 (2–4 letters + 3 digits).");


        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Course title is required.");

        if (credits < 1 || credits > 6)
            throw new DomainException("Credits must be between 1 and 6.");

        if (departmentId == Guid.Empty)
            throw new DomainException("DepartmentId is required.");

        if (semesterId == Guid.Empty)
            throw new DomainException("SemesterId is required.");

        var normalizedPrerequisites = prerequisites
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var course = new Course
        {
            CourseCode = courseCode.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Credits = credits,
            DepartmentId = departmentId,
            SemesterId = semesterId,
            Status = "Active",
            CreatedBy = createdBy?.Trim() ?? string.Empty
        };

        course.Prerequisites.AddRange(normalizedPrerequisites);

        return course;
    }

    public void Update(
    string title,
    int credits,
    Guid departmentId,
    Guid semesterId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Course title is required.");

        if (credits < 1 || credits > 6)
            throw new DomainException("Credits must be between 1 and 6.");


        if (departmentId == Guid.Empty)
            throw new DomainException("DepartmentId is required.");

        if (semesterId == Guid.Empty)
            throw new DomainException("SemesterId is required.");

        Title = title.Trim();
        Credits = credits;
        DepartmentId = departmentId;
        SemesterId = semesterId;
        MarkUpdated();
    }

    public void ChangeStatus(string newStatus)
    {
        var allowed = new[] { "Active", "Inactive", "Deprecated" };
        if (!allowed.Contains(newStatus))
            throw new DomainException("Invalid course status.");

        Status = newStatus;
        MarkUpdated();
    }

    public void SetPrerequisites(IEnumerable<string> prerequisites)
    {
        Prerequisites = prerequisites
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        MarkUpdated();
    }

    public void AddPrerequisite(string prerequisite)
    {
        if (string.IsNullOrWhiteSpace(prerequisite))
            throw new DomainException("Prerequisite is required.");

        var normalized = prerequisite.Trim();

        if (Prerequisites.Any(x => x.Equals(normalized, StringComparison.OrdinalIgnoreCase)))
            return;

        Prerequisites.Add(normalized);
        MarkUpdated();

        AddDomainEvent(new CoursePrerequisiteAddedEvent(Id, normalized));
    }

    public void RemovePrerequisite(string prerequisite)
    {
        if (string.IsNullOrWhiteSpace(prerequisite))
            throw new DomainException("Prerequisite is required.");

        var existing = Prerequisites
            .FirstOrDefault(x => x.Equals(prerequisite.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existing is null)
            throw new DomainException("Prerequisite not found.");

        Prerequisites.Remove(existing);
        MarkUpdated();

        AddDomainEvent(new CoursePrerequisiteRemovedEvent(Id, existing));
    }

    public void ReplaceGradeTemplates(IEnumerable<CourseGradeTemplate> templates)
    {
        if (templates is null)
            throw new DomainException("Grade templates are required.");

        var list = templates.ToList();

        if (!list.Any())
            throw new DomainException("At least one grade template is required.");

        if (list.Any(x => x.CourseId != Id))
            throw new DomainException("One or more grade templates do not belong to this course.");

        var duplicatedCodes = list
            .GroupBy(x => x.ComponentCode)
            .Any(g => g.Count() > 1);

        if (duplicatedCodes)
            throw new DomainException("Grade template component codes must be unique.");

        var totalWeight = decimal.Round(list.Sum(x => x.Weight), 4, MidpointRounding.AwayFromZero);
        if (totalWeight != 1m)
            throw new DomainException("Total template weight must equal 1.");

        GradeTemplates.Clear();

        foreach (var template in list.OrderBy(x => x.DisplayOrder).ThenBy(x => x.ComponentCode))
        {
            GradeTemplates.Add(template);
        }

        MarkUpdated();
    }

    public void RaiseCreatedEvent()
    {
        AddDomainEvent(new CourseCreatedEvent(
            Id,
            CourseCode,
            Title,
            Credits,
            Status,
            DepartmentId,
            SemesterId,
            PassingScore,
            Prerequisites.ToList(),
            GradeTemplates
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new CourseCreatedGradeTemplateItem(
                    x.Id,
                    x.ComponentCode,
                    x.ComponentName,
                    x.Weight,
                    x.DisplayOrder,
                    x.IsRequired))
                .ToList()
        ));
    }

    public void RaiseUpdatedEvent()
    {
        AddDomainEvent(new CourseUpdatedEvent(
            Id,
            Title,
            Credits,
            DepartmentId,
            SemesterId,
            PassingScore,
            Prerequisites.ToList(),
            GradeTemplates
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new CourseUpdatedGradeTemplateItem(
                    x.Id,
                    x.ComponentCode,
                    x.ComponentName,
                    x.Weight,
                    x.DisplayOrder,
                    x.IsRequired))
                .ToList()
        ));
    }
}