using StudentManagement.Domain.Rooms;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface IRoomRepository
{
    Task AddAsync(Room room, CancellationToken cancellationToken);
    Task<Room?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Room?> GetByRoomCodeAsync(string roomCode, CancellationToken cancellationToken);

    Task<Room?> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken);

    Task<int> GetEnrollmentCountAsync(Guid roomId, CancellationToken cancellationToken);
    void Update(Room room);
    void Remove(Room room);
}