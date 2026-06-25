using FluentValidation;

namespace StudentManagement.Application.Courses.Commands.CreateCourse;

public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.CourseCode)
            .NotEmpty()
            .WithMessage("Course code is required.")
            .MaximumLength(20);

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Course title is required.")
            .MaximumLength(200);

        RuleFor(x => x.Credits)
            .InclusiveBetween(1, 6)
            .WithMessage("Credits must be between 1 and 6.");

        RuleFor(x => x.DepartmentId)
            .NotEmpty()
            .WithMessage("Department id is required.");

        RuleFor(x => x.SemesterId)
            .NotEmpty()
            .WithMessage("Semester id is required.");

        When(x => x.Prerequisites is not null, () =>
        {
            RuleForEach(x => x.Prerequisites!)
                .NotEmpty()
                .WithMessage("Prerequisite cannot be empty.");
        });

        RuleFor(x => x.GradeTemplates)
            .NotNull()
            .Must(x => x.Count > 0)
            .WithMessage("At least one grade template is required.");

        RuleForEach(x => x.GradeTemplates)
            .SetValidator(new CreateCourseGradeTemplateItemValidator());

        RuleFor(x => x.GradeTemplates)
            .Must(HaveValidTotalWeight)
            .WithMessage("Total grade template weight must equal 1.");
    }

    private static bool HaveValidTotalWeight(List<CreateCourseGradeTemplateItem> items)
    {
        return decimal.Round(items.Sum(x => x.Weight), 4, MidpointRounding.AwayFromZero) == 1m;
    }
}

public class CreateCourseGradeTemplateItemValidator : AbstractValidator<CreateCourseGradeTemplateItem>
{
    public CreateCourseGradeTemplateItemValidator()
    {
        RuleFor(x => x.ComponentName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Weight)
            .GreaterThan(0)
            .LessThanOrEqualTo(1);
    }
}