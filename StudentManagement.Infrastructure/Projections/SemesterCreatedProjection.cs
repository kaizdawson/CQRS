using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Semesters;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class SemesterCreatedProjection : IConsumer<SemesterCreatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public SemesterCreatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<SemesterCreatedEvent> context)
    {
        var evt = context.Message;

        var existing = await _mongoContext.Semesters
            .Find(x => x.Id == evt.Id)
            .FirstOrDefaultAsync(context.CancellationToken);

        if (existing is not null)
            return;

        var document = new SemesterReadModel
        {
            Id = evt.Id,
            Name = evt.Name,
            Year = evt.Year,
            TermNumber = evt.TermNumber,
            StartDate = evt.StartDate,
            EndDate = evt.EndDate,
            IsLocked = evt.IsLocked,
            AcademicYear = evt.AcademicYear,
            UpdatedAt = DateTime.UtcNow
        };

        await _mongoContext.Semesters.InsertOneAsync(
            document,
            cancellationToken: context.CancellationToken);
    }
}