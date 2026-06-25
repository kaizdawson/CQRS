using StudentManagement.Domain.Common;
using StudentManagement.Domain.CourseGradeTemplates;

namespace StudentManagement.Domain.Grades;

public class GradeComponent : BaseEntity
{
    public Guid GradeId { get; private set; }
    public Guid CourseGradeTemplateId { get; private set; }
    public string ComponentCode { get; private set; } = default!;
    public string ComponentName { get; private set; } = default!;
    public decimal Weight { get; private set; }
    public decimal? Score { get; private set; }

    public string? Description { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsRequired { get; private set; }

    public Grade Grade { get; private set; } = default!;
    public CourseGradeTemplate CourseGradeTemplate { get; private set; } = default!;

    private GradeComponent()
    {
    }

    private GradeComponent(
        Guid gradeId,
        Guid courseGradeTemplateId,
        string componentCode,
        string componentName,
        decimal weight,
        int displayOrder,
        bool isRequired,
        string createdBy)
    {
        if (gradeId == Guid.Empty)
            throw new DomainException("GradeId is required.");

        if (courseGradeTemplateId == Guid.Empty)
            throw new DomainException("CourseGradeTemplateId is required.");

        if (string.IsNullOrWhiteSpace(componentCode))
            throw new DomainException("Component code is required.");

        if (string.IsNullOrWhiteSpace(componentName))
            throw new DomainException("Component name is required.");

        if (weight <= 0 || weight > 100)
            throw new DomainException("Weight must be between 0 and 100.");

        if (displayOrder <= 0)
            throw new DomainException("Display order must be greater than 0.");

        GradeId = gradeId;
        CourseGradeTemplateId = courseGradeTemplateId;
        ComponentCode = componentCode.Trim().ToUpperInvariant();
        ComponentName = componentName.Trim();
        Weight = decimal.Round(weight, 2, MidpointRounding.AwayFromZero);
        DisplayOrder = displayOrder;
        IsRequired = isRequired;
        CreatedBy = createdBy?.Trim() ?? string.Empty;
    }

    public static GradeComponent Create(
        Guid gradeId,
        Guid courseGradeTemplateId,
        string componentCode,
        string componentName,
        decimal weight,
        int displayOrder,
        bool isRequired,
        string createdBy)
        => new(gradeId, courseGradeTemplateId, componentCode, componentName, weight, displayOrder, isRequired, createdBy);

    public void UpdateScore(decimal? score, string? description)
    {
        if (score.HasValue && (score.Value < 0 || score.Value > 10))
            throw new DomainException("Score must be between 0 and 10.");

        Score = score.HasValue
            ? decimal.Round(score.Value, 2, MidpointRounding.AwayFromZero)
            : null;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        MarkUpdated();
    }
}