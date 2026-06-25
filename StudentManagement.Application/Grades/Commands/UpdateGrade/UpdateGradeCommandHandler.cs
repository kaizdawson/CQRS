using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Grades.Commands.UpdateGrade;

public class UpdateGradeCommandHandler
    : IRequestHandler<UpdateGradeCommand, Result>
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGradeCommandHandler(
        IEnrollmentRepository enrollmentRepository,
        ISemesterRepository semesterRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork)
    {
        _enrollmentRepository = enrollmentRepository;
        _semesterRepository = semesterRepository;
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateGradeCommand request,
        CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentRepository.GetWithGradeAsync(request.EnrollmentId, cancellationToken);
        if (enrollment is null)
            return Result.Failure("Enrollment not found.");

        if (enrollment.Grade is null)
            return Result.Failure("Grade does not exist for this enrollment.");

        if (enrollment.Room.Status != "InProgress" && enrollment.Room.Status != "Completed")
            return Result.Failure("Can only update grade when room is InProgress or Completed.");

        var semester = await _semesterRepository.GetByIdAsync(enrollment.SemesterId, cancellationToken);
        if (semester is null)
            return Result.Failure("Semester not found.");

        if (semester.IsLocked)
            return Result.Failure("Semester is locked.");

        if (enrollment.Course is null)
            return Result.Failure("Course not found.");

        var targetTemplate = enrollment.Course.GradeTemplates
            .FirstOrDefault(x => x.Id == request.CourseGradeTemplateId);

        if (targetTemplate is null)
            return Result.Failure("Course grade template not found.");

        var component = enrollment.Grade.Components
            .FirstOrDefault(x => x.CourseGradeTemplateId == request.CourseGradeTemplateId);

        if (component is null)
            return Result.Failure("Grade component not found.");

        component.UpdateScore(request.Score, request.Description);

        enrollment.Grade.Unfinalize();

        var allRequiredScored = enrollment.Grade.Components
            .Where(x => x.IsRequired)
            .All(x => x.Score.HasValue);

        if (allRequiredScored)
        {
            enrollment.Grade.FinalizeGrade("system");
            enrollment.ApplyGradeResult(
                enrollment.Grade.FinalScore,
                enrollment.Course.PassingScore);
        }
        else
        {
            enrollment.Grade.RecalculateFinalScore("system");
        }

        _enrollmentRepository.Update(enrollment);

        await _unitOfWork.CommitAsync(cancellationToken);

        if (enrollment.Grade.IsFinalized)
            await RecalculateStudentGpaAsync(enrollment.StudentId, cancellationToken);

        return Result.Success();
    }

    private async Task RecalculateStudentGpaAsync(Guid studentId, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(studentId, cancellationToken);
        if (student is null)
            return;

        var enrollments = await _enrollmentRepository
            .GetStudentEnrollmentsWithDetailsAsync(studentId, cancellationToken);

        var gradedEnrollments = enrollments
            .Where(x => x.Grade != null && x.Grade.IsFinalized && x.Status is "Completed" or "Failed")
            .ToList();

        if (gradedEnrollments.Count == 0)
        {
            student.UpdateGpa(0m);
            _studentRepository.Update(student);
            await _unitOfWork.CommitAsync(cancellationToken);
            return;
        }

        var totalWeighted = gradedEnrollments.Sum(x => x.Grade!.FinalScore * x.Course.Credits);
        var totalCredits = gradedEnrollments.Sum(x => x.Course.Credits);

        var gpa = totalCredits == 0
            ? 0m
            : decimal.Round(totalWeighted / totalCredits, 2, MidpointRounding.AwayFromZero);

        student.UpdateGpa(gpa);
        _studentRepository.Update(student);

        await _unitOfWork.CommitAsync(cancellationToken);
    }
}