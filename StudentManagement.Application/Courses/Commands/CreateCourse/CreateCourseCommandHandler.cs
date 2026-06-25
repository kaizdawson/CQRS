using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.CourseGradeTemplates;
using StudentManagement.Domain.Courses;

namespace StudentManagement.Application.Courses.Commands.CreateCourse;

public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<Guid>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCourseCommandHandler(
        ICourseRepository courseRepository,
        IDepartmentRepository departmentRepository,
        ISemesterRepository semesterRepository,
        IUnitOfWork unitOfWork)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
        _semesterRepository = semesterRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var normalizedCourseCode = request.CourseCode.Trim().ToUpperInvariant();

        if (await _courseRepository.ExistsByCourseCodeAsync(normalizedCourseCode, cancellationToken))
            return Result<Guid>.Failure("Course code already exists.");

        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
            return Result<Guid>.Failure("Department not found.");

        var semester = await _semesterRepository.GetByIdAsync(request.SemesterId, cancellationToken);
        if (semester is null)
            return Result<Guid>.Failure("Semester not found.");

        var course = Course.Create(
            normalizedCourseCode,
            request.Title,
            request.Credits,
            request.DepartmentId,
            request.SemesterId,
            request.Prerequisites,
            "system");

        var templates = request.GradeTemplates
            .Select((item, index) =>
                CourseGradeTemplate.Create(
                    course.Id,
                    $"C{index + 1}",
                    item.ComponentName,
                    item.Weight,
                    index + 1,
                    true,
                    "system"))
            .ToList();

        course.ReplaceGradeTemplates(templates);
        course.RaiseCreatedEvent();

        await _courseRepository.AddAsync(course, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(course.Id);
    }
}