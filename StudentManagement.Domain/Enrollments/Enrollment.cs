using StudentManagement.Domain.Common;
using StudentManagement.Domain.Grades;
using StudentManagement.Domain.Students;
using StudentManagement.Domain.Courses;
using StudentManagement.Domain.Semesters;
using StudentManagement.Domain.Rooms;
using System.Diagnostics;

namespace StudentManagement.Domain.Enrollments;

public class Enrollment : BaseEntity
{
    public Guid StudentId { get; private set; }
    public Guid CourseId { get; private set; }
    public Guid SemesterId { get; private set; }
    public string Status { get; private set; } = "Registered";
    public DateTime RegisteredAt { get; private set; }


    public Student Student { get; private set; } = default!;
    public Course Course { get; private set; } = default!;
    public Semester Semester { get; private set; } = default!;

    public Grade? Grade { get; private set; }

    public Guid RoomId { get; private set; }

    public Room Room { get; private set; } = default!;
    private Enrollment()
    {
    }

    private Enrollment(Guid studentId, Guid courseId,Guid roomId ,Guid semesterId)
    {
        if (studentId == Guid.Empty)
            throw new DomainException("StudentId is required.");

        if (courseId == Guid.Empty)
            throw new DomainException("CourseId is required.");

        if (roomId == Guid.Empty)
            throw new DomainException("RoomId is required.");
        
        if (semesterId == Guid.Empty)
            throw new DomainException("SemesterId is required.");

        StudentId = studentId;
        CourseId = courseId;
        RoomId = roomId;
        SemesterId = semesterId;
        Status = "Registered";
        RegisteredAt = DateTime.UtcNow;
    }

    public static Enrollment Create(
    Guid studentId,
    string studentCode,
    string studentFullName,
    string studentEmail,
    Guid courseId,
    Guid roomId,
    string roomName,
    string courseCode,
    string courseTitle,
    int courseCredits,
    Guid semesterId,
    string semesterName,
    string academicYear)
    {
        var enrollment = new Enrollment(studentId, courseId,roomId ,semesterId);

        enrollment.AddDomainEvent(new StudentEnrolledEvent(
                    enrollment.Id,
                    studentId,
                    studentCode,
                    studentFullName,
                    studentEmail,
                    courseId,
                    roomId,
                    roomName,
                    courseCode,
                    courseTitle,
                    courseCredits,
                    semesterId,
                    semesterName,
                    academicYear,
                    enrollment.Status,
                    enrollment.RegisteredAt));

        return enrollment;
    }


    public void Drop(DateTime nowUtc, DateTime semesterStartDate)
    {
        if (Status == "Dropped")
            throw new DomainException("Enrollment is already dropped.");

        if (Status == "Completed" || Status == "Failed")
            throw new DomainException("Cannot drop a completed enrollment.");

        if (Status == "InProgress")
            throw new DomainException("Cannot drop enrollment that is already in progress.");

        var allowedDropDeadline = semesterStartDate.AddDays(14);
        if (nowUtc > allowedDropDeadline)
            throw new DomainException("Drop period has expired.");

        Status = "Dropped";
        MarkUpdated();

        AddDomainEvent(new EnrollmentDroppedEvent(
            Id,
            StudentId,
            CourseId,
            SemesterId));
    }

    public void MarkCompleted()
    {
        if (Status == "Dropped")
            throw new DomainException("Dropped enrollment cannot be completed.");

        Status = "Completed";
        MarkUpdated();
    }

    public void MarkFailed()
    {
        if (Status == "Dropped")
            throw new DomainException("Dropped enrollment cannot be failed.");

        Status = "Failed";
        MarkUpdated();
    }

    public void AssignGrade(Grade grade)
    {
        if (grade is null)
            throw new DomainException("Grade is required.");

        if (Grade is not null)
            throw new DomainException("Grade has already been assigned.");

        if (grade.EnrollmentId != Id)
            throw new DomainException("Grade enrollment does not match.");

        Grade = grade;
        MarkUpdated();
    }


    public void RecordGrade(Grade grade, decimal passingScore)
    {
        if (grade is null)
            throw new DomainException("Grade is required.");

        if (Grade is not null)
            throw new DomainException("Grade has already been assigned.");

        if (grade.EnrollmentId != Id)
            throw new DomainException("Grade enrollment does not match.");

        Grade = grade;

        if (grade.FinalScore >= passingScore)
            Status = "Completed";
        else
            Status = "Failed";

        MarkUpdated();

        AddDomainEvent(new EnrollmentGradeRecordedEvent(
                Id,
                grade.FinalScore,
                Status,
                MapComponents(grade)
            ));
    }

    public void ApplyGradeResult(decimal finalScore, decimal passingScore)
    {
        if (Grade is null)
            throw new DomainException("Grade does not exist.");

        if (finalScore >= passingScore)
            Status = "Completed";
        else
            Status = "Failed";

        MarkUpdated();

        AddDomainEvent(new EnrollmentGradeRecordedEvent(
                Id,
                finalScore,
                Status,
                MapComponents(Grade)
            ));
    }

    private List<EnrollmentGradeRecordedComponentItem> MapComponents(Grade grade)
    {
        return grade.Components
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new EnrollmentGradeRecordedComponentItem(
                x.CourseGradeTemplateId,
                x.ComponentCode,
                x.ComponentName,
                x.Weight,
                x.DisplayOrder,
                x.IsRequired,
                x.Score,
                x.Description))
            .ToList();
    }

    public void StartProgress()
    {
        if (Status != "Registered")
            throw new DomainException("Only Registered enrollment can move to InProgress.");

        Status = "InProgress";
        MarkUpdated();

        AddDomainEvent(new EnrollmentStatusChangedEvent(Id, Status));
    }

    public void Complete()
    {
        if (Status != "InProgress")
            throw new DomainException("Only InProgress enrollment can move to Completed.");

        Status = "Completed";
        MarkUpdated();

        AddDomainEvent(new EnrollmentStatusChangedEvent(Id, Status));
    }
}