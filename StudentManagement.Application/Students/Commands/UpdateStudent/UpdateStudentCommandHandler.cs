using MediatR;
using StudentManagement.Application.Common.Interfaces;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Students.Commands.UpdateStudent;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, Result>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentCommandHandler(
        IStudentRepository studentRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (student is null)
            return Result.Failure("Student not found.");

        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
            return Result.Failure("Department not found.");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _studentRepository.ExistsOtherByEmailAsync(student.Id, normalizedEmail, cancellationToken))
            return Result.Failure("Email already exists.");

        student.UpdateProfile(
            request.FullName,
            request.Email,
            request.DateOfBirth,
            request.DepartmentId);

        _studentRepository.Update(student);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}