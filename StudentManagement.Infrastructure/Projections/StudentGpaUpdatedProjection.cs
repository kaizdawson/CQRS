using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Students;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class StudentGpaUpdatedProjection : IConsumer<StudentGpaUpdatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public StudentGpaUpdatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<StudentGpaUpdatedEvent> context)
    {
        var evt = context.Message;

        await _mongoContext.Students.UpdateOneAsync(
            x => x.Id == evt.Id,
            Builders<StudentReadModel>.Update
                .Set(x => x.GPA, evt.GPA)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);
    }
}