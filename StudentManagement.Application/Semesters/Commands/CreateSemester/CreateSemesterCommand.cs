using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Semesters.Commands.CreateSemester;

public record CreateSemesterCommand(
    string Name,
    int Year,
    int TermNumber,
    DateTime StartDate,
    DateTime EndDate,
    string AcademicYear
) : IRequest<Result<Guid>>;