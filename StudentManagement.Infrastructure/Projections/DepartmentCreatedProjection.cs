using MassTransit;
using StudentManagement.Domain.Departments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class DepartmentCreatedProjection : IConsumer<DepartmentCreatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public DepartmentCreatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<DepartmentCreatedEvent> context)
    {
        var evt = context.Message;

        var document = new DepartmentReadModel
        {
            Id = evt.Id,
            Code = evt.Code,
            Name = evt.Name,
            CourseCount = 0,
            StudentCount = 0,
            HeadOfDepartment = evt.HeadOfDepartment,
            UpdatedAt = DateTime.UtcNow
        };

        await _mongoContext.Departments.InsertOneAsync(document, cancellationToken: context.CancellationToken);
    }
}