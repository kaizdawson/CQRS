using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Courses.Queries.GetCourseGradebook;

public record GetCourseGradebookQuery(
    Guid CourseId
) : IRequest<Result<CourseGradebookDto>>;