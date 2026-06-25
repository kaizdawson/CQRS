using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Rooms;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _context;

    public RoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Room room, CancellationToken cancellationToken)
    {
        await _context.Rooms.AddAsync(room, cancellationToken);
    }

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Room?> GetByRoomCodeAsync(string roomCode, CancellationToken cancellationToken)
    {
        return await _context.Rooms
            .FirstOrDefaultAsync(x => x.RoomCode == roomCode, cancellationToken);
    }
    public async Task<Room?> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken)
    {
        return await _context.Rooms
            .FirstOrDefaultAsync(x => x.CourseId == courseId, cancellationToken);
    }

    public async Task<int> GetEnrollmentCountAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .CountAsync(x => x.RoomId == roomId, cancellationToken);
    }

    public void Update(Room room)
    {
        _context.Rooms.Update(room);
    }

    public void Remove(Room room)
    {
        _context.Rooms.Remove(room);
    }
}