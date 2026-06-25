using MongoDB.Bson;
using MongoDB.Driver;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.Rooms.Models;
using StudentManagement.Infrastructure.ReadStore.Models;

namespace StudentManagement.Infrastructure.ReadStore.Queries;

public class RoomReadRepository : IRoomReadRepository
{
    private readonly MongoReadDbContext _context;

    public RoomReadRepository(MongoReadDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<RoomReadDto>> GetPagedAsync(
        string? keyword,
        Guid? courseId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var filter = Builders<RoomReadModel>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalized = keyword.Trim();
            filter &= Builders<RoomReadModel>.Filter.Or(
                Builders<RoomReadModel>.Filter.Regex(x => x.RoomCode, new BsonRegularExpression(normalized, "i")),
                Builders<RoomReadModel>.Filter.Regex(x => x.Name, new BsonRegularExpression(normalized, "i")),
                Builders<RoomReadModel>.Filter.Regex(x => x.CourseCode, new BsonRegularExpression(normalized, "i")),
                Builders<RoomReadModel>.Filter.Regex(x => x.CourseTitle, new BsonRegularExpression(normalized, "i"))
            );
        }

        if (courseId.HasValue)
            filter &= Builders<RoomReadModel>.Filter.Eq(x => x.CourseId, courseId.Value);

        var totalCount = await _context.Rooms.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var items = await _context.Rooms
            .Find(filter)
            .SortBy(x => x.RoomCode)
            .ThenBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<RoomReadDto>(
            items.Select(x => new RoomReadDto
            {
                Id = x.Id,
                RoomCode = x.RoomCode,
                Name = x.Name,
                CourseId = x.CourseId,
                CourseCode = x.CourseCode,
                CourseTitle = x.CourseTitle,
                MinEnrollment = x.MinEnrollment,
                MaxEnrollment = x.MaxEnrollment,
                StudentCount = x.StudentCount,
                Status = x.Status,
                UpdatedAt = x.UpdatedAt
            }).ToList(),
            totalCount,
            page,
            pageSize);
    }

    public async Task<RoomDetailsReadDto?> GetByIdAsync(Guid roomId, CancellationToken cancellationToken)
    {
        var item = await _context.Rooms
            .Find(x => x.Id == roomId)
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
            return null;

        return new RoomDetailsReadDto
        {
            Id = item.Id,
            RoomCode = item.RoomCode,
            Name = item.Name,
            CourseId = item.CourseId,
            CourseCode = item.CourseCode,
            CourseTitle = item.CourseTitle,
            MinEnrollment = item.MinEnrollment,
            MaxEnrollment = item.MaxEnrollment,
            StudentCount = item.StudentCount,
            Status = item.Status,
            UpdatedAt = item.UpdatedAt
        };
    }
}