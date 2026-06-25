using StudentManagement.Domain.Common;
using StudentManagement.Domain.Enrollments;

namespace StudentManagement.Domain.Grades;

public class Grade : BaseEntity
{
    public Guid EnrollmentId { get; private set; }
    public decimal FinalScore { get; private set; }
    public bool IsFinalized { get; private set; }
    public DateTime? GradedAt { get; private set; }
    public string? GradedBy { get; private set; }

    public Enrollment Enrollment { get; private set; } = default!;
    public ICollection<GradeComponent> Components { get; private set; } = new List<GradeComponent>();

    private Grade()
    {
    }

    private Grade(Guid enrollmentId, string createdBy)
    {
        if (enrollmentId == Guid.Empty)
            throw new DomainException("EnrollmentId is required.");

        EnrollmentId = enrollmentId;
        FinalScore = 0m;
        IsFinalized = false;
        CreatedBy = createdBy?.Trim() ?? string.Empty;
    }

    public static Grade Create(Guid enrollmentId, string createdBy)
        => new(enrollmentId, createdBy);

    public void AddComponent(GradeComponent component)
    {
        if (component is null)
            throw new DomainException("Grade component is required.");

        if (Components.Any(x => x.ComponentCode == component.ComponentCode))
            throw new DomainException($"Grade component '{component.ComponentCode}' already exists.");

        Components.Add(component);
        MarkUpdated();
    }

    public void UpdateScore(decimal score, string gradedBy)
    {
        if (score < 0 || score > 10)
            throw new DomainException("Score must be between 0 and 10.");

        FinalScore = decimal.Round(score, 2, MidpointRounding.AwayFromZero);
        GradedAt = DateTime.UtcNow;
        GradedBy = gradedBy?.Trim() ?? string.Empty;
        IsFinalized = true;

        MarkUpdated();

        AddDomainEvent(new GradeUpdatedEvent(
            Id,
            EnrollmentId,
            FinalScore));
    }

    public void RecalculateFinalScore(string gradedBy)
    {
        if (!Components.Any())
            throw new DomainException("Grade components are required.");

        var totalWeight = Components.Sum(x => x.Weight);
        if (decimal.Round(totalWeight, 4, MidpointRounding.AwayFromZero) != 1m)
            throw new DomainException("Total grade component weight must equal 1.");

        var weightedTotal = Components.Sum(x => (x.Score ?? 0m) * x.Weight);

        FinalScore = decimal.Round(weightedTotal, 2, MidpointRounding.AwayFromZero);
        GradedAt = DateTime.UtcNow;
        GradedBy = gradedBy?.Trim() ?? string.Empty;

        MarkUpdated();
    }

    public void FinalizeGrade(string gradedBy)
    {
        if (Components.Any(x => x.IsRequired && !x.Score.HasValue))
            throw new DomainException("Cannot finalize grade when required component scores are missing.");

        RecalculateFinalScore(gradedBy);
        IsFinalized = true;
        MarkUpdated();
    }

    public void Unfinalize()
    {
        IsFinalized = false;
        MarkUpdated();
    }
}