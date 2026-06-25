using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Rooms;
using StudentManagement.Infrastructure.ReadStore;

namespace StudentManagement.Infrastructure.Projections;

public class RoomStatusChangedProjection : IConsumer<RoomStatusChangedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public RoomStatusChangedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<RoomStatusChangedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<ReadStore.Models.RoomReadModel>.Update
            .Set(x => x.Status, evt.Status)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _readDbContext.Rooms.UpdateOneAsync(
            x => x.Id == evt.RoomId,
            update,
            cancellationToken: context.CancellationToken);
    }
}