using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Queries.GetRooms;

public record GetRoomsQuery(
    string? Keyword,
    Guid? CourseId,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<RoomReadDto>>>;