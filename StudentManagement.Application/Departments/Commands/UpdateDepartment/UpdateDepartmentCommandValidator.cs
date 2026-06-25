using FluentValidation;

namespace StudentManagement.Application.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Department id is required.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Department name is required.")
            .MaximumLength(200);

        RuleFor(x => x.HeadOfDepartment)
            .NotEmpty()
            .WithMessage("Head of Department is required.")
            .MaximumLength(200);
    }
}