using StudentManagement.Domain.Semesters;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface ISemesterRepository
{
    Task<Semester?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Semester>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(Semester semester, CancellationToken cancellationToken);
    void Update(Semester semester);
}