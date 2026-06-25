using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface IStudentReadRepository
{
    Task<StudentDetailsReadDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<StudentReadDto>> GetPagedAsync(
        string? keyword,
        string? status,
        Guid? departmentId,
        decimal? minGpa,
        decimal? maxGpa,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}