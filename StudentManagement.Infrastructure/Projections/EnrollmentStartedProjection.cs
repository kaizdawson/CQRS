using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class EnrollmentStartedProjection : IConsumer<EnrollmentStartedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public EnrollmentStartedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<EnrollmentStartedEvent> context)
    {
        var evt = context.Message;

        await _readDbContext.Enrollments.UpdateOneAsync(
            x => x.Id == evt.EnrollmentId,
            Builders<EnrollmentReadModel>.Update
                .Set(x => x.Status, evt.Status)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);
    }
}