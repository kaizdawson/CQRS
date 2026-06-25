using MediatR;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Application.Common.Models;
using StudentManagement.Domain.CourseGradeTemplates;

namespace StudentManagement.Application.Courses.Commands.UpdateCourse;

public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ISemesterRepository _semesterRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCourseCommandHandler(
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

    public async Task<Result> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdWithGradeTemplatesAsync(request.Id, cancellationToken);
        if (course is null)
            return Result.Failure("Course not found.");

        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
            return Result.Failure("Department not found.");

        var semester = await _semesterRepository.GetByIdAsync(request.SemesterId, cancellationToken);
        if (semester is null)
            return Result.Failure("Semester not found.");

        course.Update(
            request.Title,
            request.Credits,
            request.DepartmentId,
            request.SemesterId);

        course.SetPrerequisites(request.Prerequisites);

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
        course.RaiseUpdatedEvent();

        _courseRepository.Update(course);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}