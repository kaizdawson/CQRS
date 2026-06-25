using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Infrastructure.ReadStore.Models;

public class RoomReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string RoomCode { get; set; } = default!;
    public string Name { get; set; } = default!;

    [BsonRepresentation(BsonType.String)]
    public Guid CourseId { get; set; }

    public string CourseCode { get; set; } = default!;
    public string CourseTitle { get; set; } = default!;

    public int MinEnrollment { get; set; }
    public int MaxEnrollment { get; set; }

    public int StudentCount { get; set; }

    public string Status { get; set; } = default!;
    public DateTime UpdatedAt { get; set; }
}