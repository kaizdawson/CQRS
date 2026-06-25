using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
            return Result.Failure("Department not found.");

        var normalizedName = request.Name.Trim();
        var normalizedHeadOfDepartment = request.HeadOfDepartment.Trim();

        department.Update(normalizedName, normalizedHeadOfDepartment);

        _departmentRepository.Update(department);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}