using StudentManagement.Domain.Students;

namespace StudentManagement.Application.Common.Interfaces.Persistence;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Student?> GetByStudentCodeAsync(string studentCode, CancellationToken cancellationToken);
    Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> ExistsByStudentCodeAsync(string studentCode, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    Task<bool> ExistsOtherByEmailAsync(Guid studentId, string email, CancellationToken cancellationToken);

    Task AddAsync(Student student, CancellationToken cancellationToken);
    void Update(Student student);


}