using FluentValidation;

namespace StudentManagement.Application.Grades.Commands.RecordGrade;

public class RecordGradeCommandValidator : AbstractValidator<RecordGradeCommand>
{
    public RecordGradeCommandValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .NotEmpty();

        RuleFor(x => x.CourseGradeTemplateId)
            .NotEmpty();

        RuleFor(x => x.Score)
            .InclusiveBetween(0.0m, 10.0m);
    }
}