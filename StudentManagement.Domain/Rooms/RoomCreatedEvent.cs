using StudentManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Domain.Rooms;

public record RoomCreatedEvent(
    Guid Id,
    string RoomCode,
    string Name,
    Guid CourseId,
    int MinEnrollment,
    int MaxEnrollment,
    string Status
) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}