using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using StudentManagement.Application.Common.Models;

namespace StudentManagement.Application.Students.Commands.CreateStudent;

public record CreateStudentCommand(
    string StudentCode,
    string FullName,
    string Email,
    DateOnly DateOfBirth,
    Guid DepartmentId
) : IRequest<Result<Guid>>;