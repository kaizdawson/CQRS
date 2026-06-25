using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Semesters.Models;

namespace StudentManagement.Application.Semesters.Queries.GetSemesterById;

public class GetSemesterByIdQueryHandler : IRequestHandler<GetSemesterByIdQuery, Result<SemesterDto>>
{
    private readonly ISemesterReadRepository _semesterReadRepository;

    public GetSemesterByIdQueryHandler(ISemesterReadRepository semesterReadRepository)
    {
        _semesterReadRepository = semesterReadRepository;
    }

    public async Task<Result<SemesterDto>> Handle(GetSemesterByIdQuery request, CancellationToken cancellationToken)
    {
        var semester = await _semesterReadRepository.GetByIdAsync(request.Id, cancellationToken);

        return semester is null
            ? Result<SemesterDto>.Failure("Semester not found.")
            : Result<SemesterDto>.Success(semester);
    }
}