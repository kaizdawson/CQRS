using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Courses;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class CoursePrerequisiteAddedProjection : IConsumer<CoursePrerequisiteAddedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public CoursePrerequisiteAddedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<CoursePrerequisiteAddedEvent> context)
    {
        var message = context.Message;


        var update = Builders<CourseReadModel>.Update
            .AddToSet(x => x.Prerequisites, message.Prerequisite)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Courses.UpdateOneAsync(
            x => x.Id == message.CourseId,
            update,
            cancellationToken: context.CancellationToken);
    }
}