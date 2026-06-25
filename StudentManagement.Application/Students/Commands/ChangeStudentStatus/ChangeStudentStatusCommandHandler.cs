using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Students.Commands.ChangeStudentStatus;

public class ChangeStudentStatusCommandHandler : IRequestHandler<ChangeStudentStatusCommand, Result>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeStudentStatusCommandHandler(
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(ChangeStudentStatusCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (student is null)
            return Result.Failure("Student not found.");

        var normalizedStatus = request.Status.Trim();

        student.ChangeStatus(normalizedStatus);

        _studentRepository.Update(student);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}