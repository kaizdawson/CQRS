using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Students.Models;

namespace StudentManagement.Application.Students.Queries.GetStudentGpaHistory;

public record GetStudentGpaHistoryQuery(Guid StudentId)
    : IRequest<Result<List<StudentGpaHistoryDto>>>;