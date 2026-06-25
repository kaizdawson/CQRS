using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Semesters.Commands.UpdateSemester;

public record UpdateSemesterCommand(
    Guid Id,
    string Name,
    int Year,
    int TermNumber,
    DateTime StartDate,
    DateTime EndDate,
    string AcademicYear
) : IRequest<Result>;