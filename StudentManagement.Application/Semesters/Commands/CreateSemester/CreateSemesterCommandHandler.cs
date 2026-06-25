using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.Semesters;

namespace StudentManagement.Application.Semesters.Commands.CreateSemester;

public class CreateSemesterCommandHandler : IRequestHandler<CreateSemesterCommand, Result<Guid>>
{
    private readonly ISemesterRepository _semesterRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSemesterCommandHandler(
        ISemesterRepository semesterRepository,
        IUnitOfWork unitOfWork)
    {
        _semesterRepository = semesterRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateSemesterCommand request, CancellationToken cancellationToken)
    {
        var semester = Semester.Create(
            request.Name,
            request.Year,
            request.TermNumber,
            request.StartDate,
            request.EndDate,
            request.AcademicYear,
            "system");

        await _semesterRepository.AddAsync(semester, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(semester.Id);
    }
}