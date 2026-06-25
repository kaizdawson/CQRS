using StudentManagement.Application.Semesters.Models;

namespace StudentManagement.Application.Common.Interfaces.ReadStore;

public interface ISemesterReadRepository
{
    Task<SemesterDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<SemesterDto>> GetAllAsync(CancellationToken cancellationToken);
}