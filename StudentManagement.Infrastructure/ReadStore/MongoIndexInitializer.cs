using MongoDB.Driver;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore;

public class MongoIndexInitializer
{
    private readonly MongoReadDbContext _context;

    public MongoIndexInitializer(MongoReadDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await CreateStudentIndexes(ct);
        await CreateCourseIndexes(ct);
        await CreateEnrollmentIndexes(ct);
        await CreateDepartmentIndexes(ct);
        await CreateRoomIndexes(ct);
    }

    private async Task CreateStudentIndexes(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<StudentReadModel>>
        {
            new(
                Builders<StudentReadModel>.IndexKeys.Ascending(x => x.StudentCode),
                new CreateIndexOptions { Unique = true }),

            new(
                Builders<StudentReadModel>.IndexKeys.Ascending(x => x.Email),
                new CreateIndexOptions { Unique = true }),

            new(
                Builders<StudentReadModel>.IndexKeys.Ascending(x => x.Status))
        };

        await _context.Students.Indexes.CreateManyAsync(models, ct);
    }

    private async Task CreateCourseIndexes(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<CourseReadModel>>
        {
            new(
                Builders<CourseReadModel>.IndexKeys.Ascending(x => x.CourseCode),
                new CreateIndexOptions { Unique = true }),

            new(
                Builders<CourseReadModel>.IndexKeys.Ascending(x => x.Status))
        };

        await _context.Courses.Indexes.CreateManyAsync(models, ct);
    }

    private async Task CreateEnrollmentIndexes(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<EnrollmentReadModel>>
        {
            new(
                Builders<EnrollmentReadModel>.IndexKeys.Ascending(x => x.StudentId)),

            new(
                Builders<EnrollmentReadModel>.IndexKeys.Ascending(x => x.CourseId)),

            new(
                Builders<EnrollmentReadModel>.IndexKeys.Ascending(x => x.SemesterId)),

            new(
                Builders<EnrollmentReadModel>.IndexKeys.Ascending(x => x.Status))
        };

        await _context.Enrollments.Indexes.CreateManyAsync(models, ct);
    }

    private async Task CreateDepartmentIndexes(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<DepartmentReadModel>>
        {
            new(
                Builders<DepartmentReadModel>.IndexKeys.Ascending(x => x.Code),
                new CreateIndexOptions { Unique = true })
        };

        await _context.Departments.Indexes.CreateManyAsync(models, ct);
    }

    private async Task CreateRoomIndexes(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<RoomReadModel>>
    {
        new(
            Builders<RoomReadModel>.IndexKeys.Ascending(x => x.CourseId)),

        new(
            Builders<RoomReadModel>.IndexKeys.Ascending(x => x.Name))
    };

        await _context.Rooms.Indexes.CreateManyAsync(models, ct);
    }
}