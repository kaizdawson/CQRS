using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Courses.Queries.GetCourseGradeTemplates;

public record GetCourseGradeTemplatesQuery(Guid CourseId)
    : IRequest<Result<CourseGradeTemplatesDto>>;