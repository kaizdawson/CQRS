using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class EnrollmentStatusChangedProjection : IConsumer<EnrollmentStatusChangedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public EnrollmentStatusChangedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<EnrollmentStatusChangedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<EnrollmentReadModel>.Update
            .Set(x => x.Status, evt.Status)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _readDbContext.Enrollments.UpdateOneAsync(
            x => x.Id == evt.EnrollmentId,
            update,
            cancellationToken: context.CancellationToken);
    }
}