using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class EnrollmentDroppedProjection : IConsumer<EnrollmentDroppedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public EnrollmentDroppedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<EnrollmentDroppedEvent> context)
    {
        var evt = context.Message;

        await _readDbContext.Enrollments.UpdateOneAsync(
            x => x.Id == evt.EnrollmentId,
            Builders<EnrollmentReadModel>.Update
                .Set(x => x.Status, "Dropped")
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);

        await _readDbContext.Courses.UpdateOneAsync(
            x => x.Id == evt.CourseId,
            Builders<CourseReadModel>.Update
                .Inc(x => x.EnrollmentCount, -1)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);

        await _readDbContext.Students.UpdateOneAsync(
            x => x.Id == evt.StudentId,
            Builders<StudentReadModel>.Update
                .Inc(x => x.EnrollmentCount, -1)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);

        var enrollment = await _readDbContext.Enrollments
            .Find(x => x.Id == evt.EnrollmentId)
            .FirstOrDefaultAsync(context.CancellationToken);

        if (enrollment is not null)
        {
            await _readDbContext.Rooms.UpdateOneAsync(
                x => x.Id == enrollment.Room.Id,
                Builders<RoomReadModel>.Update
                    .Inc(x => x.StudentCount, -1)
                    .Set(x => x.UpdatedAt, DateTime.UtcNow),
                cancellationToken: context.CancellationToken);
        }
    }
}