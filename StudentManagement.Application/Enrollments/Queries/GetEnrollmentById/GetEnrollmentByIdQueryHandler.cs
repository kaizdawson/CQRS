using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Enrollments.Models;

namespace StudentManagement.Application.Enrollments.Queries.GetEnrollmentById;

public class GetEnrollmentByIdQueryHandler
    : IRequestHandler<GetEnrollmentByIdQuery, Result<EnrollmentReadDto>>
{
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetEnrollmentByIdQueryHandler(IEnrollmentReadRepository enrollmentReadRepository)
    {
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<EnrollmentReadDto>> Handle(
        GetEnrollmentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var enrollment = await _enrollmentReadRepository
            .GetByIdAsync(request.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return Result<EnrollmentReadDto>.Failure("Enrollment not found.");

        return Result<EnrollmentReadDto>.Success(enrollment);
    }
}