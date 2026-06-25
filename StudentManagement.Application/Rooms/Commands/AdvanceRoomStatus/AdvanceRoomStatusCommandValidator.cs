using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.AdvanceRoomStatus;

public class AdvanceRoomStatusCommandValidator : AbstractValidator<AdvanceRoomStatusCommand>
{
    public AdvanceRoomStatusCommandValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room id is required.");
    }
}