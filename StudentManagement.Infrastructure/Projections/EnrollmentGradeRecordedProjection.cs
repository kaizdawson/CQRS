using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class EnrollmentGradeRecordedProjection : IConsumer<EnrollmentGradeRecordedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public EnrollmentGradeRecordedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<EnrollmentGradeRecordedEvent> context)
    {
        var message = context.Message;

        var gradeComponents = message.Components
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new EnrollmentGradeTemplateItemReadModel
            {
                CourseGradeTemplateId = x.CourseGradeTemplateId,
                ComponentCode = x.ComponentCode,
                ComponentName = x.ComponentName,
                Weight = x.Weight,
                DisplayOrder = x.DisplayOrder,
                IsRequired = x.IsRequired,
                Score = x.Score,
                Description = x.Description
            })
            .ToList();

        var update = Builders<EnrollmentReadModel>.Update
            .Set(x => x.Grade, message.FinalScore)
            .Set(x => x.Status, message.Status)
            .Set(x => x.GradeComponents, gradeComponents)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _mongoContext.Enrollments.UpdateOneAsync(
            x => x.Id == message.EnrollmentId,
            update,
            cancellationToken: context.CancellationToken);

        Console.WriteLine($"GradeProjection => matched: {result.MatchedCount}, modified: {result.ModifiedCount}");
    }
}