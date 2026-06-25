using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Enrollments.Commands.DropEnrollment;

public class DropEnrollmentCommandHandler : IRequestHandler<DropEnrollmentCommand, Result>
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DropEnrollmentCommandHandler(
        IEnrollmentRepository enrollmentRepository,
        ISemesterRepository semesterRepository,
        IUnitOfWork unitOfWork)
    {
        _enrollmentRepository = enrollmentRepository;
        _semesterRepository = semesterRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DropEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(request.EnrollmentId, cancellationToken);
        if (enrollment is null)
            return Result.Failure("Enrollment not found.");

        var semester = await _semesterRepository.GetByIdAsync(enrollment.SemesterId, cancellationToken);
        if (semester is null)
            return Result.Failure("Semester not found.");

        if (semester.IsLocked)
            return Result.Failure("Semester is locked.");

        var nowUtc = DateTime.UtcNow;
        var semesterStartDate = semester.StartDate;

        enrollment.Drop(nowUtc, semesterStartDate);
        _enrollmentRepository.Update(enrollment);

        await _unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();
    }
}