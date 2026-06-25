using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Queries.GetRoomById;

public record GetRoomByIdQuery(Guid Id) : IRequest<Result<RoomDetailsReadDto>>;