using StudentManagement.Domain.Common;
using StudentManagement.Domain.Courses;
using StudentManagement.Domain.Enrollments;

namespace StudentManagement.Domain.Rooms;

public class Room : BaseEntity
{
    public string RoomCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public Guid CourseId { get; private set; }

    public int MinEnrollment { get; private set; }
    public int MaxEnrollment { get; private set; }
    public string Status { get; private set; } = "NotStarted";
    public Course Course { get; private set; } = default!;

    public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();
    private Room()
    {
    }

    public static Room Create(
        string roomCode,
        string name,
        Guid courseId,
        int minEnrollment,
        int maxEnrollment,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(roomCode))
            throw new DomainException("Room code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Room name is required.");

        if (courseId == Guid.Empty)
            throw new DomainException("CourseId is required.");

        if (minEnrollment <= 0)
            throw new DomainException("Min enrollment must be greater than 0.");

        if (maxEnrollment < minEnrollment)
            throw new DomainException("Max enrollment must be greater than Min Enrollment.");

        var room = new Room
        {
            RoomCode = roomCode.Trim(),
            Name = name.Trim(),
            CourseId = courseId,
            MinEnrollment = minEnrollment,
            MaxEnrollment = maxEnrollment,
            Status = "NotStarted",
            CreatedBy = createdBy?.Trim() ?? string.Empty
        };

        room.AddDomainEvent(new RoomCreatedEvent(
            room.Id,
            room.RoomCode,
            room.Name,
            room.CourseId,
            room.MinEnrollment,
            room.MaxEnrollment,
            room.Status));

        return room;
    }

    public void Update(string roomCode, string name, int minEnrollment, int maxEnrollment, int currentEnrollmentCount)
    {
        if (string.IsNullOrWhiteSpace(roomCode))
            throw new DomainException("Room code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Room name is required.");

        if (minEnrollment <= 0)
            throw new DomainException("Min enrollment must be greater than 0.");

        if (maxEnrollment <= minEnrollment)
            throw new DomainException("Max enrollment must be greater than min enrollment.");

        if (maxEnrollment < currentEnrollmentCount)
            throw new DomainException(
                $"Cannot set max enrollment to {maxEnrollment} because the room already has {currentEnrollmentCount} enrolled students.");

        RoomCode = roomCode.Trim();
        Name = name.Trim();
        MinEnrollment = minEnrollment;
        MaxEnrollment = maxEnrollment;
        MarkUpdated();

        AddDomainEvent(new RoomUpdatedEvent(
            Id,
            RoomCode,
            Name,
            CourseId,
            MinEnrollment,
            MaxEnrollment));
    }

    public void StartEnrollment()
    {
        if (Status != "NotStarted")
            throw new DomainException("Only NotStarted room can move to Started.");

        Status = "Started";
        MarkUpdated();

        AddDomainEvent(new RoomStatusChangedEvent(Id, Status));
    }

    public void StartTeaching()
    {
        if (Status != "Started")
            throw new DomainException("Only Started room can move to InProgress.");

        Status = "InProgress";
        MarkUpdated();

        AddDomainEvent(new RoomStatusChangedEvent(Id, Status));
    }

    public void Complete()
    {
        if (Status != "InProgress")
            throw new DomainException("Only InProgress room can move to Completed.");

        Status = "Completed";
        MarkUpdated();

        AddDomainEvent(new RoomStatusChangedEvent(Id, Status));
    }


    public void RaiseDeletedEvent()
    {
        AddDomainEvent(new RoomDeletedEvent(
            Id,
            CourseId));
    }
}