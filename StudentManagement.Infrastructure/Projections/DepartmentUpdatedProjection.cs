using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Departments;
using StudentManagement.Infrastructure.ReadStore;

namespace StudentManagement.Infrastructure.Projections;

public class DepartmentUpdatedProjection : IConsumer<DepartmentUpdatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public DepartmentUpdatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<DepartmentUpdatedEvent> context)
    {
        var evt = context.Message;

        var update = Builders<ReadStore.Models.DepartmentReadModel>.Update
            .Set(x => x.Name, evt.Name)
            .Set(x => x.HeadOfDepartment, evt.HeadOfDepartment)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _mongoContext.Departments.UpdateOneAsync(
            x => x.Id == evt.Id,
            update,
            cancellationToken: context.CancellationToken);
    }
}