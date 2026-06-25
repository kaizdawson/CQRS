using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Queries.GetRooms;

public class GetRoomsQueryHandler
    : IRequestHandler<GetRoomsQuery, Result<PagedResult<RoomReadDto>>>
{
    private readonly IRoomReadRepository _roomReadRepository;

    public GetRoomsQueryHandler(IRoomReadRepository roomReadRepository)
    {
        _roomReadRepository = roomReadRepository;
    }

    public async Task<Result<PagedResult<RoomReadDto>>> Handle(
        GetRoomsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _roomReadRepository.GetPagedAsync(
            request.Keyword,
            request.CourseId,
            request.Page,
            request.PageSize,
            cancellationToken);

        return Result<PagedResult<RoomReadDto>>.Success(result);
    }
}