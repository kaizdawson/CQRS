using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StudentManagement.Infrastructure.ReadStore.Models;

public class CourseReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string CourseCode { get; set; } = default!;
    public string Title { get; set; } = default!;
    public int Credits { get; set; }
    public string Status { get; set; } = default!;
    public int MaxEnrollment { get; set; }

    public DepartmentSummary Department { get; set; } = new();
    public List<string> Prerequisites { get; set; } = [];

    public List<CourseGradeTemplateReadModel> GradeTemplates { get; set; } = [];
    public int EnrollmentCount { get; set; }
    public DateTime UpdatedAt { get; set; }

}
