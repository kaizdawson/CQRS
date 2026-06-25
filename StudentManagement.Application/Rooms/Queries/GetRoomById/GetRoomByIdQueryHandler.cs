using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Queries.GetRoomById;

public class GetRoomByIdQueryHandler
    : IRequestHandler<GetRoomByIdQuery, Result<RoomDetailsReadDto>>
{
    private readonly IRoomReadRepository _roomReadRepository;

    public GetRoomByIdQueryHandler(IRoomReadRepository roomReadRepository)
    {
        _roomReadRepository = roomReadRepository;
    }

    public async Task<Result<RoomDetailsReadDto>> Handle(
        GetRoomByIdQuery request,
        CancellationToken cancellationToken)
    {
        var room = await _roomReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (room is null)
            return Result<RoomDetailsReadDto>.Failure("Room not found.");

        return Result<RoomDetailsReadDto>.Success(room);
    }
}