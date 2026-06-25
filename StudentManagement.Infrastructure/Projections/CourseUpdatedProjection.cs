using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Courses;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class CourseUpdatedProjection : IConsumer<CourseUpdatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public CourseUpdatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<CourseUpdatedEvent> context)
    {
        var message = context.Message;

        var update = Builders<CourseReadModel>.Update
            .Set(x => x.Title, message.Title)
            .Set(x => x.Credits, message.Credits)
            .Set(x => x.Prerequisites, message.Prerequisites)
            .Set(x => x.GradeTemplates, message.GradeTemplates
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new CourseGradeTemplateReadModel
                {
                    Id = x.Id,
                    ComponentCode = x.ComponentCode,
                    ComponentName = x.ComponentName,
                    Weight = x.Weight,
                    DisplayOrder = x.DisplayOrder,
                    IsRequired = x.IsRequired
                })
                .ToList())
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Courses.UpdateOneAsync(
            x => x.Id == message.Id,
            update,
            cancellationToken: context.CancellationToken);
    }
}