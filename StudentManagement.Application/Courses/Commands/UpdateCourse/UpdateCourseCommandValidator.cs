using FluentValidation;

namespace StudentManagement.Application.Courses.Commands.UpdateCourse;

public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Credits)
            .InclusiveBetween(1, 6);

        RuleFor(x => x.DepartmentId)
            .NotEmpty();

        RuleFor(x => x.SemesterId)
            .NotEmpty();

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
            .SetValidator(new UpdateCourseGradeTemplateItemValidator());

        RuleFor(x => x.GradeTemplates)
            .Must(HaveValidTotalWeight)
            .WithMessage("Total grade template weight must equal 1.");
    }

    private static bool HaveValidTotalWeight(List<UpdateCourseGradeTemplateItem> items)
    {
        return decimal.Round(items.Sum(x => x.Weight), 4, MidpointRounding.AwayFromZero) == 1m;
    }
}

public class UpdateCourseGradeTemplateItemValidator : AbstractValidator<UpdateCourseGradeTemplateItem>
{
    public UpdateCourseGradeTemplateItemValidator()
    {
        RuleFor(x => x.ComponentName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Weight)
            .GreaterThan(0)
            .LessThanOrEqualTo(1);
    }
}