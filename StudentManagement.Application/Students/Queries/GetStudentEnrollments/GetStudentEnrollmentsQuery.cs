using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudentEnrollments;

public record GetStudentEnrollmentsQuery(Guid StudentId)
    : IRequest<Result<List<StudentEnrollmentDto>>>;