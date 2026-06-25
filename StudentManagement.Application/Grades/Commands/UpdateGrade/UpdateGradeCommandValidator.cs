using FluentValidation;

namespace StudentManagement.Application.Grades.Commands.UpdateGrade;

public class UpdateGradeCommandValidator : AbstractValidator<UpdateGradeCommand>
{
    public UpdateGradeCommandValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .NotEmpty();

        RuleFor(x => x.CourseGradeTemplateId)
            .NotEmpty();

        RuleFor(x => x.Score)
            .InclusiveBetween(0.0m, 10.0m);
    }
}