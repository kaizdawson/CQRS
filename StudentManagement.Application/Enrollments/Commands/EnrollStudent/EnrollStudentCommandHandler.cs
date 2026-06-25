using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.Enrollments;

namespace StudentManagement.Application.Enrollments.Commands.EnrollStudent;

public class EnrollStudentCommandHandler
    : IRequestHandler<EnrollStudentCommand, Result<Guid>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EnrollStudentCommandHandler(
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        IEnrollmentRepository enrollmentRepository,
        ISemesterRepository semesterRepository,
        IRoomRepository roomRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _semesterRepository = semesterRepository;
        _roomRepository = roomRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        EnrollStudentCommand request,
        CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Result<Guid>.Failure("Student not found.");

        if (student.Status != "Active")
            return Result<Guid>.Failure("Only active student can enroll.");

        var course = await _courseRepository.GetWithPrerequisitesAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result<Guid>.Failure("Course not found.");

        if (course.Status != "Active")
            return Result<Guid>.Failure("Only active course can be enrolled.");

        var semester = await _semesterRepository.GetByIdAsync(course.SemesterId, cancellationToken);
        if (semester is null)
            return Result<Guid>.Failure("Semester not found.");

        if (semester.IsLocked)
            return Result<Guid>.Failure("Semester is locked.");

        var room = await _roomRepository.GetByCourseIdAsync(course.Id, cancellationToken);
        if (room is null)
            return Result<Guid>.Failure("Course does not have a room yet.");

        if (room.Status != "Started")
            return Result<Guid>.Failure("This room is not open for enrollment.");

        var completedCourseCodes = await _enrollmentRepository
            .GetCompletedCourseCodesAsync(request.StudentId, cancellationToken);

        var missingPrerequisites = course.Prerequisites
            .Except(completedCourseCodes, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (missingPrerequisites.Any())
        {
            return Result<Guid>.Failure(
                $"Student has not completed required prerequisites: {string.Join(", ", missingPrerequisites)}.");
        }

        if (await _enrollmentRepository.ExistsAsync(
            request.StudentId,
            request.CourseId,
            course.SemesterId,
            cancellationToken))
        {
            return Result<Guid>.Failure("Student already enrolled in this course for this semester.");
        }

        var currentCredits = await _enrollmentRepository
            .GetSemesterCreditsAsync(request.StudentId, course.SemesterId, cancellationToken);

        if (currentCredits + course.Credits > 24)
            return Result<Guid>.Failure("Exceeds max 24 credits per semester.");

        var currentEnrollmentCount = await _enrollmentRepository
            .GetEnrollmentCountByRoomAsync(room.Id, cancellationToken);

        if (currentEnrollmentCount >= room.MaxEnrollment)
            return Result<Guid>.Failure("Room has reached max enrollment.");

        var enrollment = Enrollment.Create(
            student.Id,
            student.StudentCode,
            student.FullName,
            student.Email,
            course.Id,
            room.Id,
            room.Name,
            course.CourseCode,
            course.Title,
            course.Credits,
            semester.Id,
            semester.Name,
            semester.AcademicYear);

        await _enrollmentRepository.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(enrollment.Id);
    }
}