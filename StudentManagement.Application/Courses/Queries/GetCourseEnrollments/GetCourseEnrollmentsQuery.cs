using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;


namespace StudentManagement.Application.Courses.Queries.GetCourseEnrollments;

public record GetCourseEnrollmentsQuery(Guid CourseId) : IRequest<Result<List<CourseEnrollmentDto>>>;