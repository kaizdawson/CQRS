using MediatR;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Grades.Models;

namespace StudentManagement.Application.Grades.Queries.GetEnrollmentGradeTemplate;

public class GetEnrollmentGradeTemplateQueryHandler
    : IRequestHandler<GetEnrollmentGradeTemplateQuery, Result<EnrollmentGradeTemplateDto>>
{
    private readonly IEnrollmentReadRepository _enrollmentReadRepository;

    public GetEnrollmentGradeTemplateQueryHandler(IEnrollmentReadRepository enrollmentReadRepository)
    {
        _enrollmentReadRepository = enrollmentReadRepository;
    }

    public async Task<Result<EnrollmentGradeTemplateDto>> Handle(
        GetEnrollmentGradeTemplateQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _enrollmentReadRepository.GetGradeTemplateAsync(
            request.EnrollmentId,
            cancellationToken);

        return result is null
            ? Result<EnrollmentGradeTemplateDto>.Failure("Enrollment not found.")
            : Result<EnrollmentGradeTemplateDto>.Success(result);
    }
}