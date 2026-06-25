using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Departments.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
            return Result.Failure("Department not found.");

        if (await _departmentRepository.HasAnyStudentAsync(request.Id, cancellationToken))
            return Result.Failure("Cannot delete department because it has students.");

        if (await _departmentRepository.HasAnyActiveCourseAsync(request.Id, cancellationToken))
            return Result.Failure("Cannot delete department because it has active courses.");

        department.MarkDeleted();
        _departmentRepository.Remove(department);

        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}