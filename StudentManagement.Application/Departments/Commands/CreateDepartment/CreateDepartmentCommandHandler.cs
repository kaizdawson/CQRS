using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.Departments;

namespace StudentManagement.Application.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<Guid>>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var normalizedName = request.Name.Trim();
        var normalizedHeadOfDepartment = request.HeadOfDepartment.Trim();

        if (await _departmentRepository.ExistsByCodeAsync(normalizedCode, cancellationToken))
            return Result<Guid>.Failure("Department code already exists.");

        var department = Department.Create(
            normalizedCode,
            normalizedName,
            normalizedHeadOfDepartment,
            "system");

        await _departmentRepository.AddAsync(department, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(department.Id);
    }
}

