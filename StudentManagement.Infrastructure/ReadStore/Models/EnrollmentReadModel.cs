using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StudentManagement.Infrastructure.ReadStore.Models;

public class EnrollmentReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid StudentId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid CourseId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid SemesterId { get; set; }

    public StudentMini Student { get; set; } = new();
    public CourseMini Course { get; set; } = new();
    public SemesterMini Semester { get; set; } = new();

    public string Status { get; set; } = default!;
    public decimal? Grade { get; set; }
    public int CourseCredits { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public RoomMini Room { get; set; } = new();

    public List<EnrollmentGradeTemplateItemReadModel> GradeComponents { get; set; } = [];
}

public class StudentMini
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string StudentCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
}

public class CourseMini
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string CourseCode { get; set; } = default!;
    public string Title { get; set; } = default!;
}

public class SemesterMini
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;
    public string AcademicYear { get; set; } = default!;
}

public class RoomMini
{
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;

    public string Status { get; set; } = default!;
}

public class EnrollmentGradeTemplateItemReadModel
{
    [BsonRepresentation(BsonType.String)]
    public Guid CourseGradeTemplateId { get; set; }

    public string ComponentCode { get; set; } = default!;
    public string ComponentName { get; set; } = default!;
    public decimal Weight { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; }

    public decimal? Score { get; set; }
    public string? Description { get; set; }
}