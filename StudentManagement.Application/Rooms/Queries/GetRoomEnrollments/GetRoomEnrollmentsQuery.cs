using MediatR;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Enrollments.Models;
using StudentManagement.Application.Rooms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Application.Rooms.Queries.GetRoomEnrollments;

public record GetRoomEnrollmentsQuery(Guid RoomId)
    : IRequest<Result<List<RoomEnrollmentDto>>>;