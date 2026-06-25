using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.Students;

namespace StudentManagement.Application.Students.Commands.CreateStudent;

public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Result<Guid>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentCommandHandler(
        IStudentRepository studentRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
            return Result<Guid>.Failure("Department not found.");

        if (await _studentRepository.ExistsByStudentCodeAsync(request.StudentCode, cancellationToken))
            return Result<Guid>.Failure("Student code already exists.");

        if (await _studentRepository.ExistsByEmailAsync(request.Email.ToLowerInvariant(), cancellationToken))
            return Result<Guid>.Failure("Email already exists.");

        var student = Student.Create(
            request.StudentCode,
            request.FullName,
            request.Email,
            request.DateOfBirth,
            request.DepartmentId,
            department.Code,
            department.Name,
            "system");

        await _studentRepository.AddAsync(student, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(student.Id);
    }
}