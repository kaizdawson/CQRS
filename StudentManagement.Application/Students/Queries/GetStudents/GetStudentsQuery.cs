using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudents;

public record GetStudentsQuery(
    string? Keyword,
    string? Status,
    Guid? DepartmentId,
    decimal? MinGpa,
    decimal? MaxGpa,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResult<StudentReadDto>>;