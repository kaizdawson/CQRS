using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StudentManagement.Infrastructure.ReadStore.Models;

public class StudentReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string StudentCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Status { get; set; } = default!;
    public decimal GPA { get; set; }

    public DepartmentSummary Department { get; set; } = new();
    public int EnrollmentCount { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class DepartmentSummary
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}