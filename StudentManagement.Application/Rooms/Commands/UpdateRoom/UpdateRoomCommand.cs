using MediatR;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.UpdateRoom;

public record UpdateRoomCommand(
    Guid Id,
    string RoomCode,    
    string Name,
    int MinEnrollment,
    int MaxEnrollment
) : IRequest<Result>;