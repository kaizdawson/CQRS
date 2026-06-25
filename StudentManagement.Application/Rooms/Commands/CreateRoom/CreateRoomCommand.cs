using MediatR;
using StudentManagement.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Commands.CreateRoom;

public record CreateRoomCommand(
    string RoomCode,
    string Name,
    Guid CourseId,
    int MinEnrollment,
    int MaxEnrollment
) : IRequest<Result<Guid>>;