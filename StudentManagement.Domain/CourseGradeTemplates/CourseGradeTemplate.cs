using StudentManagement.Domain.Common;
using StudentManagement.Domain.Courses;

namespace StudentManagement.Domain.CourseGradeTemplates;

public class CourseGradeTemplate : BaseEntity
{
    public Guid CourseId { get; private set; }
    public string ComponentCode { get; private set; } = default!;
    public string ComponentName { get; private set; } = default!;
    public decimal Weight { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsRequired { get; private set; }

    public Course Course { get; private set; } = default!;

    private CourseGradeTemplate()
    {
    }

    private CourseGradeTemplate(
        Guid courseId,
        string componentCode,
        string componentName,
        decimal weight,
        int displayOrder,
        bool isRequired,
        string createdBy)
    {
        if (courseId == Guid.Empty)
            throw new DomainException("CourseId is required.");

        if (string.IsNullOrWhiteSpace(componentCode))
            throw new DomainException("Component code is required.");

        if (string.IsNullOrWhiteSpace(componentName))
            throw new DomainException("Component name is required.");

        if (weight <= 0 || weight > 1)
            throw new DomainException("Weight must be between 0 and 1.");

        if (displayOrder <= 0)
            throw new DomainException("Display order must be greater than 0.");

        CourseId = courseId;
        ComponentCode = componentCode.Trim().ToUpperInvariant();
        ComponentName = componentName.Trim();
        Weight = decimal.Round(weight, 2, MidpointRounding.AwayFromZero);
        DisplayOrder = displayOrder;
        IsRequired = isRequired;
        CreatedBy = createdBy?.Trim() ?? string.Empty;
    }

    public static CourseGradeTemplate Create(
    Guid courseId,
    string componentCode,
    string componentName,
    decimal weight,
    int displayOrder,
    bool isRequired,
    string createdBy)
    {
        var template = new CourseGradeTemplate(
            courseId,
            componentCode,
            componentName,
            weight,
            displayOrder,
            isRequired,
            createdBy);

        return template;
    }

    public void Update(
        string componentName,
        decimal weight,
        int displayOrder,
        bool isRequired)
    {
        if (string.IsNullOrWhiteSpace(componentName))
            throw new DomainException("Component name is required.");

        if (weight <= 0 || weight > 1)
            throw new DomainException("Weight must be between 0 and 1.");

        if (displayOrder <= 0)
            throw new DomainException("Display order must be greater than 0.");

        ComponentName = componentName.Trim();
        Weight = decimal.Round(weight, 2, MidpointRounding.AwayFromZero);
        DisplayOrder = displayOrder;
        IsRequired = isRequired;

        MarkUpdated();

    }
}