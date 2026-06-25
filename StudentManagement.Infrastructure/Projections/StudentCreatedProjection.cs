using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Students;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class StudentCreatedProjection : IConsumer<StudentCreatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public StudentCreatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<StudentCreatedEvent> context)
    {
        var evt = context.Message;

        var document = new StudentReadModel
        {
            Id = evt.Id,
            StudentCode = evt.StudentCode,
            FullName = evt.FullName,
            Email = evt.Email,
            Status = evt.Status,
            GPA = evt.GPA,
            Department = new DepartmentSummary
            {
                Id = evt.DepartmentId,
                Code = evt. DepartmentCode,
                Name = evt. DepartmentName
            },
            EnrollmentCount = 0,
            UpdatedAt = DateTime.UtcNow
        };

        await _mongoContext.Students.InsertOneAsync(document, cancellationToken: context.CancellationToken);

        await _mongoContext.Departments.UpdateOneAsync(
     x => x.Id == evt.DepartmentId,
     Builders<DepartmentReadModel>.Update
         .Inc(x => x.StudentCount, 1)
         .Set(x => x.UpdatedAt, DateTime.UtcNow),
     cancellationToken: context.CancellationToken);
    }
}