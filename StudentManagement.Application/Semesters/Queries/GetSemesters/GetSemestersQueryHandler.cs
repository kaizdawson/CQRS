using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Semesters.Models;

namespace StudentManagement.Application.Semesters.Queries.GetSemesters;

public class GetSemestersQueryHandler : IRequestHandler<GetSemestersQuery, Result<List<SemesterDto>>>
{
    private readonly ISemesterReadRepository _semesterReadRepository;

    public GetSemestersQueryHandler(ISemesterReadRepository semesterReadRepository)
    {
        _semesterReadRepository = semesterReadRepository;
    }

    public async Task<Result<List<SemesterDto>>> Handle(GetSemestersQuery request, CancellationToken cancellationToken)
    {
        var result = await _semesterReadRepository.GetAllAsync(cancellationToken);
        return Result<List<SemesterDto>>.Success(result);
    }
}