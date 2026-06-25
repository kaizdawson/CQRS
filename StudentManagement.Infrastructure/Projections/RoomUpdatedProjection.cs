using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Rooms;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class RoomUpdatedProjection : IConsumer<RoomUpdatedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public RoomUpdatedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<RoomUpdatedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<RoomReadModel>.Update
            .Set(x => x.RoomCode, evt.RoomCode)
            .Set(x => x.Name, evt.Name)
            .Set(x => x.MinEnrollment, evt.MinEnrollment)
            .Set(x => x.MaxEnrollment, evt.MaxEnrollment)
            .Set(x => x.UpdatedAt, evt.OccurredOnUtc);

        await _readDbContext.Rooms.UpdateOneAsync(
            x => x.Id == evt.Id,
            update,
            cancellationToken: context.CancellationToken);
    }
}