using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Semesters.Commands.UpdateSemester;

public class UpdateSemesterCommandHandler : IRequestHandler<UpdateSemesterCommand, Result>
{
    private readonly ISemesterRepository _semesterRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSemesterCommandHandler(
        ISemesterRepository semesterRepository,
        IUnitOfWork unitOfWork)
    {
        _semesterRepository = semesterRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateSemesterCommand request, CancellationToken cancellationToken)
    {
        var semester = await _semesterRepository.GetByIdAsync(request.Id, cancellationToken);

        if (semester is null)
            return Result.Failure("Semester not found.");

        semester.Update(
            request.Name,
            request.Year,
            request.TermNumber,
            request.StartDate,
            request.EndDate,
            request.AcademicYear);

        _semesterRepository.Update(semester);

        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}