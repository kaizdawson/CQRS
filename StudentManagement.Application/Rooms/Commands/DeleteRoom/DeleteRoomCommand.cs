using MediatR;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.DeleteRoom;

public record DeleteRoomCommand(Guid Id) : IRequest<Result>;