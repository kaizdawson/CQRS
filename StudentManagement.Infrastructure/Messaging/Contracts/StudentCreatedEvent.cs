using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Infrastructure.Messaging.Contracts;

public record StudentCreatedEvent(
    Guid Id,
    string StudentCode,
    string FullName,
    string Email,
    string Status,
    decimal GPA,
    Guid DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    DateTime UpdatedAt
);