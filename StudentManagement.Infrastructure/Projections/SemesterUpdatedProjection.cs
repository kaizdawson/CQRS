using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Semesters;
using StudentManagement.Infrastructure.ReadStore;

namespace StudentManagement.Infrastructure.Projections;

public class SemesterUpdatedProjection : IConsumer<SemesterUpdatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public SemesterUpdatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<SemesterUpdatedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<ReadStore.Models.SemesterReadModel>.Update
            .Set(x => x.Name, evt.Name)
            .Set(x => x.Year, evt.Year)
            .Set(x => x.TermNumber, evt.TermNumber)
            .Set(x => x.StartDate, evt.StartDate)
            .Set(x => x.EndDate, evt.EndDate)
            .Set(x => x.IsLocked, evt.IsLocked)
            .Set(x => x.AcademicYear, evt.AcademicYear)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Semesters.UpdateOneAsync(
            x => x.Id == evt.Id,
            update,
            cancellationToken: context.CancellationToken);
    }
}