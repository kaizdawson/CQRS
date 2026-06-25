using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Enrollments.Models;

namespace StudentManagement.Application.Enrollments.Queries.GetEnrollmentById;

public record GetEnrollmentByIdQuery(Guid EnrollmentId)
    : IRequest<Result<EnrollmentReadDto>>;