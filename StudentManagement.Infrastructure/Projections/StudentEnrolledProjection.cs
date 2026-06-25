using MassTransit;
using MongoDB.Driver;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.Projections;

public class StudentEnrolledProjection : IConsumer<StudentEnrolledEvent>
{
    private readonly MongoReadDbContext _readDbContext;

    public StudentEnrolledProjection(MongoReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task Consume(ConsumeContext<StudentEnrolledEvent> context)
    {
        var evt = context.Message;

        var existing = await _readDbContext.Enrollments
            .Find(x => x.Id == evt.EnrollmentId)
            .FirstOrDefaultAsync(context.CancellationToken);

        if (existing is not null)
            return;

        var readModel = new EnrollmentReadModel
        {
            Id = evt.EnrollmentId,
            StudentId = evt.StudentId,
            CourseId = evt.CourseId,
            SemesterId = evt.SemesterId,
            Student = new StudentMini
            {
                Id = evt.StudentId,
                StudentCode = evt.StudentCode,
                FullName = evt.StudentFullName,
                Email = evt.StudentEmail
            },
            Course = new CourseMini
            {
                Id = evt.CourseId,
                CourseCode = evt.CourseCode,
                Title = evt.CourseTitle
            },
            Room = new RoomMini
            {
                Id = evt.RoomId,
                Name = evt.RoomName,
                Status= "Started"
            },
            Semester = new SemesterMini
            {
                Id = evt.SemesterId,
                Name = evt.SemesterName,
                AcademicYear = evt.AcademicYear
            },
            Status = evt.Status,
            Grade = null,
            CourseCredits = evt.CourseCredits,
            RegisteredAt = evt.RegisteredAt,
            UpdatedAt = DateTime.UtcNow,
            GradeComponents = []
        };

        await _readDbContext.Enrollments.InsertOneAsync(
            readModel,
            cancellationToken: context.CancellationToken);

        await _readDbContext.Courses.UpdateOneAsync(
            x => x.Id == evt.CourseId,
            Builders<CourseReadModel>.Update
                .Inc(x => x.EnrollmentCount, 1)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);

        await _readDbContext.Students.UpdateOneAsync(
            x => x.Id == evt.StudentId,
            Builders<StudentReadModel>.Update
                .Inc(x => x.EnrollmentCount, 1)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);

        await _readDbContext.Rooms.UpdateOneAsync(
            x => x.Id == evt.RoomId,
            Builders<RoomReadModel>.Update
                .Inc(x => x.StudentCount, 1)
                .Set(x => x.UpdatedAt, DateTime.UtcNow),
            cancellationToken: context.CancellationToken);
    }
}