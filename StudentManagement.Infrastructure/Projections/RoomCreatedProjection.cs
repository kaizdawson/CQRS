using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Rooms;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class RoomCreatedProjection : IConsumer<RoomCreatedEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public RoomCreatedProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<RoomCreatedEvent> context)
    {
        var evt = context.Message;

        var existing = await _readDbContext.Rooms
            .Find(x => x.Id == evt.Id)
            .FirstOrDefaultAsync(context.CancellationToken);

        if (existing is not null)
            return;

        var course = await _readDbContext.Courses
            .Find(x => x.Id == evt.CourseId)
            .FirstOrDefaultAsync(context.CancellationToken);

        var model = new RoomReadModel
        {
            Id = evt.Id,
            RoomCode = evt.RoomCode,
            Name = evt.Name,
            CourseId = evt.CourseId,
            CourseCode = course?.CourseCode ?? string.Empty,
            CourseTitle = course?.Title ?? string.Empty,
            MinEnrollment = evt.MinEnrollment,
            MaxEnrollment = evt.MaxEnrollment,
            Status = evt.Status,
            StudentCount = 0,
            UpdatedAt = evt.OccurredOnUtc
        };

        await _readDbContext.Rooms.InsertOneAsync(model, cancellationToken: context.CancellationToken);
    }
}