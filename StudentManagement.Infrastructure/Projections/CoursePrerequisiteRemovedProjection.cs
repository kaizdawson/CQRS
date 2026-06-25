using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Courses;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class CoursePrerequisiteRemovedProjection : IConsumer<CoursePrerequisiteRemovedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public CoursePrerequisiteRemovedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<CoursePrerequisiteRemovedEvent> context)
    {
        var message = context.Message;

        var update = Builders<CourseReadModel>.Update
            .Pull(x => x.Prerequisites, message.Prerequisite)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Courses.UpdateOneAsync(
            x => x.Id == message.CourseId,
            update,
            cancellationToken: context.CancellationToken);
    }
}