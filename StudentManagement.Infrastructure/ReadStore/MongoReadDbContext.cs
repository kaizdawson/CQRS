using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore;

public class MongoReadDbContext
{
    private readonly IMongoDatabase _database;

    public MongoReadDbContext(IMongoClient client, IConfiguration configuration)
    {
        var databaseName = configuration["MongoSettings:DatabaseName"]
            ?? throw new InvalidOperationException("MongoSettings:DatabaseName is missing.");

        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<StudentReadModel> Students
        => _database.GetCollection<StudentReadModel>("students_read");

    public IMongoCollection<CourseReadModel> Courses
        => _database.GetCollection<CourseReadModel>("courses_read");

    public IMongoCollection<EnrollmentReadModel> Enrollments
        => _database.GetCollection<EnrollmentReadModel>("enrollments_read");

    public IMongoCollection<DepartmentReadModel> Departments
        => _database.GetCollection<DepartmentReadModel>("departments_read");

    public IMongoCollection<SemesterReadModel> Semesters =>
    _database.GetCollection<SemesterReadModel>("semesters_read");

    public IMongoCollection<RoomReadModel> Rooms
    => _database.GetCollection<RoomReadModel>("rooms_read");
}