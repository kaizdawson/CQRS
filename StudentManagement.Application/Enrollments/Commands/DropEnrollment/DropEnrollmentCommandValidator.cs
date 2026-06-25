using FluentValidation;

namespace StudentManagement.Application.Enrollments.Commands.DropEnrollment;

public class DropEnrollmentCommandValidator : AbstractValidator<DropEnrollmentCommand>
{
    public DropEnrollmentCommandValidator()
    {
        RuleFor(x => x.EnrollmentId).NotEmpty();
    }
}