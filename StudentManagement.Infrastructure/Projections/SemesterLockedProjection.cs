using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Semesters;
using StudentManagement.Infrastructure.ReadStore;

namespace StudentManagement.Infrastructure.Projections;

public class SemesterLockedProjection : IConsumer<SemesterLockedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public SemesterLockedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<SemesterLockedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<ReadStore.Models.SemesterReadModel>.Update
            .Set(x => x.IsLocked, true)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Semesters.UpdateOneAsync(
            x => x.Id == evt.Id,
            update,
            cancellationToken: context.CancellationToken);
    }
}