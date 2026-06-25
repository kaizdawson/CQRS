namespace StudentManagement.Application.Common.Models;

public class PagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; }
    public long TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }

    public PagedResult(IEnumerable<T> items, long totalCount, int page, int pageSize)
    {
        Items = items.ToList().AsReadOnly();
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}