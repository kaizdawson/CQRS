using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.Grades;

namespace StudentManagement.Application.Grades.Commands.RecordGrade;

public class RecordGradeCommandHandler
    : IRequestHandler<RecordGradeCommand, Result<Guid>>
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IGradeRepository _gradeRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RecordGradeCommandHandler(
        IEnrollmentRepository enrollmentRepository,
        IGradeRepository gradeRepository,
        ISemesterRepository semesterRepository,
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork)
    {
        _enrollmentRepository = enrollmentRepository;
        _gradeRepository = gradeRepository;
        _semesterRepository = semesterRepository;
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        RecordGradeCommand request,
        CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentRepository.GetWithGradeAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return Result<Guid>.Failure("Enrollment not found.");

        if (enrollment.Room.Status != "InProgress")
            return Result<Guid>.Failure("Can only record grade when room is InProgress.");

        var semester = await _semesterRepository.GetByIdAsync(enrollment.SemesterId, cancellationToken);
        if (semester is null)
            return Result<Guid>.Failure("Semester not found.");

        if (semester.IsLocked)
            return Result<Guid>.Failure("Semester is locked.");

        if (enrollment.Course is null)
            return Result<Guid>.Failure("Course not found.");

        var courseTemplates = enrollment.Course.GradeTemplates
            .OrderBy(x => x.DisplayOrder)
            .ToList();

        if (!courseTemplates.Any())
            return Result<Guid>.Failure("Course grade templates are not configured.");

        var targetTemplate = courseTemplates
            .FirstOrDefault(x => x.Id == request.CourseGradeTemplateId);

        if (targetTemplate is null)
            return Result<Guid>.Failure("Course grade template not found.");

        if (enrollment.Grade is null)
        {
            var grade = Grade.Create(enrollment.Id, "system");

            foreach (var template in courseTemplates)
            {
                var component = GradeComponent.Create(
                    grade.Id,
                    template.Id,
                    template.ComponentCode,
                    template.ComponentName,
                    template.Weight,
                    template.DisplayOrder,
                    template.IsRequired,
                    "system");

                grade.AddComponent(component);
            }

            enrollment.AssignGrade(grade);
            await _gradeRepository.AddAsync(grade, cancellationToken);
        }

        var targetComponent = enrollment.Grade!.Components
            .FirstOrDefault(x => x.CourseGradeTemplateId == request.CourseGradeTemplateId);

        if (targetComponent is null)
            return Result<Guid>.Failure("Grade component not found.");

        if (targetComponent.Score.HasValue)
            return Result<Guid>.Failure("This component score already exists. Use update endpoint.");

        targetComponent.UpdateScore(request.Score, request.Description);

        RecalculateAndFinalizeIfPossible(enrollment);

        _enrollmentRepository.Update(enrollment);
        await _unitOfWork.CommitAsync(cancellationToken);

        if (enrollment.Grade!.IsFinalized)
            await RecalculateStudentGpaAsync(enrollment.StudentId, cancellationToken);

        return Result<Guid>.Success(enrollment.Grade!.Id);
    }

    private static void RecalculateAndFinalizeIfPossible(Domain.Enrollments.Enrollment enrollment)
    {
        var grade = enrollment.Grade!;
        var course = enrollment.Course!;

        grade.Unfinalize();

        var allRequiredScored = grade.Components
            .Where(x => x.IsRequired)
            .All(x => x.Score.HasValue);

        if (allRequiredScored)
        {
            grade.FinalizeGrade("system");
            enrollment.ApplyGradeResult(grade.FinalScore, course.PassingScore);
        }
        else
        {
            grade.RecalculateFinalScore("system");
        }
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