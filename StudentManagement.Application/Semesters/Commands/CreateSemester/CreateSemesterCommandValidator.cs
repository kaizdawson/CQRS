using FluentValidation;

namespace StudentManagement.Application.Semesters.Commands.CreateSemester;

public class CreateSemesterCommandValidator : AbstractValidator<CreateSemesterCommand>
{
    public CreateSemesterCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Semester name is required.")
            .MaximumLength(100).WithMessage("Semester name must not exceed 100 characters.");

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 3000).WithMessage("Invalid year.");

        RuleFor(x => x.TermNumber)
            .InclusiveBetween(1, 4).WithMessage("Term number must be between 1 and 4.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.")
            .GreaterThan(x => x.StartDate).WithMessage("EndDate must be greater than StartDate.");

        RuleFor(x => x.AcademicYear)
            .NotEmpty().WithMessage("Academic year is required.")
            .MaximumLength(20).WithMessage("Academic year must not exceed 20 characters.");
    }
}