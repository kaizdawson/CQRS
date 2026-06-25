using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Courses;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class CourseCreatedProjection : IConsumer<CourseCreatedEvent>
{
    private readonly MongoReadDbContext _mongoContext;

    public CourseCreatedProjection(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task Consume(ConsumeContext<CourseCreatedEvent> context)
    {
        var message = context.Message;

        var department = await _mongoContext.Departments
            .Find(x => x.Id == message.DepartmentId)
            .FirstOrDefaultAsync(context.CancellationToken);

        var course = new CourseReadModel
        {
            Id = message.Id,
            CourseCode = message.CourseCode,
            Title = message.Title,
            Credits = message.Credits,
            Status = message.Status,
            EnrollmentCount = 0,
            UpdatedAt = DateTime.UtcNow,
            Department = department is null
                ? new DepartmentSummary()
                : new DepartmentSummary
                {
                    Id = department.Id,
                    Code = department.Code,
                    Name = department.Name
                },
            Prerequisites = message.Prerequisites,
            GradeTemplates = message.GradeTemplates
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
                .ToList()
        };

        await _mongoContext.Courses.InsertOneAsync(course, cancellationToken: context.CancellationToken);
    }
}