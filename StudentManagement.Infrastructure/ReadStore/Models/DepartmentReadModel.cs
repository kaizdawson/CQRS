using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StudentManagement.Infrastructure.ReadStore.Models;

public class DepartmentReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string HeadOfDepartment { get; set; } = default!;
    public int StudentCount { get; set; }
    public int CourseCount { get; set; }
    public DateTime UpdatedAt { get; set; }
}