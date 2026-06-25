using FluentValidation;

namespace StudentManagement.Application.Students.Commands.ChangeStudentStatus;

public class ChangeStudentStatusCommandValidator : AbstractValidator<ChangeStudentStatusCommand>
{
    private static readonly string[] ValidStatuses =
    [
        "Active",
        "Suspended",
        "Graduated",
        "Expelled"
    ];

    public ChangeStudentStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Student id is required.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required.")
            .Must(status => ValidStatuses.Contains(status.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid student status.");
    }
}