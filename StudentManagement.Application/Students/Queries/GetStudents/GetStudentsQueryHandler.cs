using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudents;

public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, PagedResult<StudentReadDto>>
{
    private readonly IStudentReadRepository _studentReadRepository;

    public GetStudentsQueryHandler(IStudentReadRepository studentReadRepository)
    {
        _studentReadRepository = studentReadRepository;
    }

    public async Task<PagedResult<StudentReadDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        return await _studentReadRepository.GetPagedAsync(
            request.Keyword,
            request.Status,
            request.DepartmentId,
            request.MinGpa,
            request.MaxGpa,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}