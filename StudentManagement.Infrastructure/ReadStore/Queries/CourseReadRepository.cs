using MongoDB.Bson;
using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Courses.Models;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class CourseReadRepository : ICourseReadRepository
{
    private readonly MongoReadDbContext _mongoContext;

    public CourseReadRepository(MongoReadDbContext mongoContext)
    {
        _mongoContext = mongoContext;
    }

    public async Task<CourseDetailsReadDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var course = await _mongoContext.Courses
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        return course is null ? null : Map(course);
    }

    public async Task<PagedResult<CourseReadDto>> GetPagedAsync(
        string? keyword,
        string? status,
        Guid? departmentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var filter = Builders<CourseReadModel>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            filter &= Builders<CourseReadModel>.Filter.Or(
                Builders<CourseReadModel>.Filter.Regex(x => x.CourseCode, new BsonRegularExpression(keyword, "i")),
                Builders<CourseReadModel>.Filter.Regex(x => x.Title, new BsonRegularExpression(keyword, "i")));
        }

        if (!string.IsNullOrWhiteSpace(status))
            filter &= Builders<CourseReadModel>.Filter.Eq(x => x.Status, status);

        if (departmentId.HasValue)
            filter &= Builders<CourseReadModel>.Filter.Eq(x => x.Department.Id, departmentId.Value);

        var total = await _mongoContext.Courses.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await _mongoContext.Courses
            .Find(filter)
            .SortBy(x => x.CourseCode)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<CourseReadDto>(
            items.Select(MapList).ToList(),
            total,
            page,
            pageSize);
    }

    private static CourseReadDto MapList(CourseReadModel x)
    {
        return new CourseReadDto
        {
            Id = x.Id,
            CourseCode = x.CourseCode,
            Title = x.Title,
            Credits = x.Credits,
            Status = x.Status
        };
    }

    private static CourseDetailsReadDto Map(CourseReadModel x)
    {
        return new CourseDetailsReadDto
        {
            Id = x.Id,
            CourseCode = x.CourseCode,
            Title = x.Title,
            Credits = x.Credits,
            Status = x.Status,
            UpdatedAt = x.UpdatedAt,
            Department = new DepartmentSummaryDto
            {
                Id = x.Department.Id,
                Code = x.Department.Code,
                Name = x.Department.Name
            },
            Prerequisites = x.Prerequisites,
            GradeTemplates = x.GradeTemplates
                .OrderBy(t => t.DisplayOrder)
                .ThenBy(t => t.ComponentCode)
                .Select(t => new CourseGradeTemplateDetailsDto
                {
                    Id = t.Id,
                    ComponentCode = t.ComponentCode,
                    ComponentName = t.ComponentName,
                    Weight = t.Weight,
                    DisplayOrder = t.DisplayOrder,
                    IsRequired = t.IsRequired
                })
                .ToList()
        };
    }

    public async Task<CourseGradebookDto?> GetGradebookByCourseIdAsync(
    Guid courseId,
    CancellationToken cancellationToken)
    {
        var course = await _mongoContext.Courses
            .Find(x => x.Id == courseId)
            .FirstOrDefaultAsync(cancellationToken);

        if (course is null)
            return null;


        var enrollments = await _mongoContext.Enrollments
            .Find(x => x.CourseId == courseId)
            .SortBy(x => x.Student.FullName)
            .ToListAsync(cancellationToken);

        return new CourseGradebookDto
        {
            CourseId = course.Id,
            CourseCode = course.CourseCode,
            CourseTitle = course.Title,
            Templates = course.GradeTemplates
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.ComponentCode)
                .Select(x => new CourseGradebookTemplateDto
                {
                    Id = x.Id,
                    ComponentCode = x.ComponentCode,
                    ComponentName = x.ComponentName,
                    Weight = x.Weight,
                    DisplayOrder = x.DisplayOrder,
                    IsRequired = x.IsRequired
                })
                .ToList(),
            Students = enrollments
                .Select(e => new CourseGradebookStudentRowDto
                {
                    EnrollmentId = e.Id,
                    StudentId = e.StudentId,
                    StudentCode = e.Student.StudentCode,
                    StudentName = e.Student.FullName,
                    Email = e.Student.Email,
                    Status = e.Status,
                    FinalScore = e.Grade,
                    IsFinalized = e.Grade.HasValue,
                    Scores = e.GradeComponents
                        .OrderBy(x => x.DisplayOrder)
                        .ThenBy(x => x.ComponentCode)
                        .Select(x => new CourseGradebookCellDto
                        {
                            CourseGradeTemplateId = x.CourseGradeTemplateId,
                            Score = x.Score
                        })
                        .ToList()
                })
                .ToList()
        };
    }

    public async Task<CourseGradeTemplatesDto?> GetGradeTemplatesByCourseIdAsync(
    Guid courseId,
    CancellationToken cancellationToken)
    {
        var course = await _mongoContext.Courses
            .Find(x => x.Id == courseId)
            .FirstOrDefaultAsync(cancellationToken);

        if (course is null)
            return null;

        return new CourseGradeTemplatesDto
        {
            CourseId = course.Id,
            CourseCode = course.CourseCode,
            CourseTitle = course.Title,
            GradeTemplates = course.GradeTemplates
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.ComponentCode)
                .Select(x => new CourseGradeTemplateDetailsDto
                {
                    Id = x.Id,
                    ComponentCode = x.ComponentCode,
                    ComponentName = x.ComponentName,
                    Weight = x.Weight,
                    DisplayOrder = x.DisplayOrder,
                    IsRequired = x.IsRequired
                })
                .ToList()
        };
    }
}