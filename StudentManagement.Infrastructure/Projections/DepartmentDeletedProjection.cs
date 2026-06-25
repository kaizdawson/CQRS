using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Departments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class DepartmentDeletedProjection : IConsumer<DepartmentDeletedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public DepartmentDeletedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<DepartmentDeletedEvent> context)
    {
        var evt = context.Message;

        await _mongoContext.Departments.DeleteOneAsync(
    Builders<DepartmentReadModel>.Filter.Eq(x => x.Id, evt.Id),
    context.CancellationToken);
    }
}