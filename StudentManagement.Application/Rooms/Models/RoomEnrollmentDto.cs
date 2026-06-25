using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Models;

public class RoomEnrollmentDto
{
    public Guid EnrollmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentCode { get; set; } = default!;
    public string StudentName { get; set; } = default!;
    public string Email { get; set; } = default!;

    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = default!;
    public string AcademicYear { get; set; } = default!;

    public string Status { get; set; } = default!;
    public decimal? Grade { get; set; }

    public DateTime RegisteredAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}