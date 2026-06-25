using FluentValidation;

namespace StudentManagement.Application.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Department code is required.")
            .MaximumLength(20);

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