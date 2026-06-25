using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Enrollments.Commands.DropEnrollment;

public record DropEnrollmentCommand(Guid EnrollmentId) : IRequest<Result>;