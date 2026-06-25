using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Grades.Models;

namespace StudentManagement.Application.Grades.Queries.GetEnrollmentGradeTemplate;

public record GetEnrollmentGradeTemplateQuery(Guid EnrollmentId)
    : IRequest<Result<EnrollmentGradeTemplateDto>>;