using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.StartRoomProgress;

public class StartRoomProgressCommandValidator : AbstractValidator<StartRoomProgressCommand>
{
    public StartRoomProgressCommandValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty();
    }
}