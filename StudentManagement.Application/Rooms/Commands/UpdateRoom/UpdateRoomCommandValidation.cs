using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.UpdateRoom;

public class UpdateRoomCommandValidator : AbstractValidator<UpdateRoomCommand>
{
    public UpdateRoomCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.RoomCode)
            .NotEmpty()
            .WithMessage("Room code is required.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Room name is required.")
            .MaximumLength(100);

        RuleFor(x => x.MinEnrollment)
            .GreaterThan(0)
            .WithMessage("Min enrollment must be greater than 0.");

        RuleFor(x => x.MaxEnrollment)
            .GreaterThan(0)
            .WithMessage("Max enrollment must be greater than 0.");

        RuleFor(x => x)
            .Must(x => x.MaxEnrollment > x.MinEnrollment)
            .WithMessage("Max enrollment must be greater than min enrollment.");
    }
}