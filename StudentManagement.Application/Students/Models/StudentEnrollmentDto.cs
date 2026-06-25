using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Students.Models;
public class StudentEnrollmentDto
{
    public Guid EnrollmentId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseCode { get; set; } = default!;
    public string CourseName { get; set; } = default!;
    public int Credits { get; set; }

    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;

    public DateTime EnrolledAt { get; set; }
    public string? Status { get; set; }
    public decimal? Grade { get; set; }
}