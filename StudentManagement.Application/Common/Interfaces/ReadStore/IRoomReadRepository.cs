using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface IRoomReadRepository
{
    Task<PagedResult<RoomReadDto>> GetPagedAsync(
        string? keyword,
        Guid? courseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<RoomDetailsReadDto?> GetByIdAsync(Guid roomId, CancellationToken cancellationToken);
}