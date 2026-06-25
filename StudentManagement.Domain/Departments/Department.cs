using StudentManagement.Domain.Common;

namespace StudentManagement.Domain.Departments;

public class Department : BaseEntity
{
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string HeadOfDepartment { get; private set; } = default!;

    private Department()
    {
    }

    public static Department Create(
        string code,
        string name,
        string headOfDepartment,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Department code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Department name is required.");

        if (string.IsNullOrWhiteSpace(headOfDepartment))
            throw new DomainException("Head of Department is required.");

        var department = new Department
        {
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            HeadOfDepartment = headOfDepartment.Trim(),
            CreatedBy = createdBy?.Trim() ?? string.Empty
        };

        department.AddDomainEvent(new DepartmentCreatedEvent(
            department.Id,
            department.Code,
            department.Name,
            department.HeadOfDepartment));

        return department;
    }

    public void Update(string name, string headOfDepartment)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Department name is required.");

        if (string.IsNullOrWhiteSpace(headOfDepartment))
            throw new DomainException("Head of Department is required.");

        Name = name.Trim();
        HeadOfDepartment = headOfDepartment.Trim();
        MarkUpdated();

        AddDomainEvent(new DepartmentUpdatedEvent(
            Id,
            Name,
            HeadOfDepartment));
    }

    public void MarkDeleted()
    {
        AddDomainEvent(new DepartmentDeletedEvent(Id));
    }
}