using FluentValidation;

namespace StudentManagement.Application.Semesters.Commands.UpdateSemester;

public class UpdateSemesterCommandValidator : AbstractValidator<UpdateSemesterCommand>
{
    public UpdateSemesterCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name).NotEmpty();

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 3000);

        RuleFor(x => x.TermNumber)
            .InclusiveBetween(1, 4);

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate);
    }
}