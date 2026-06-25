using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface ICourseReadRepository
{
    Task<PagedResult<CourseReadDto>> GetPagedAsync(
        string? keyword,
        string? status,
        Guid? departmentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<CourseDetailsReadDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<CourseGradebookDto?> GetGradebookByCourseIdAsync(Guid courseId, CancellationToken cancellationToken);

    Task<CourseGradeTemplatesDto?> GetGradeTemplatesByCourseIdAsync( Guid courseId, CancellationToken cancellationToken);
}