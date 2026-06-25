using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Semesters.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Semesters.Queries.GetSemesters;

public record GetSemestersQuery() : IRequest<Result<List<SemesterDto>>>;