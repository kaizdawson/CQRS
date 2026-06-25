using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Semesters.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Semesters.Queries.GetSemesterById;
public record GetSemesterByIdQuery(Guid Id) : IRequest<Result<SemesterDto>>;