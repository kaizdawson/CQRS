using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Rooms;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class RoomDeletedProjection : IConsumer<RoomDeletedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public RoomDeletedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<RoomDeletedEvent> context)
    {
        var evt = context.Message;

        await _readDbContext.Rooms.DeleteOneAsync(
            x => x.Id == evt.Id,
            context.CancellationToken);
    }
}