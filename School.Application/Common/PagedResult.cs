namespace School.Application.Common;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new(); // safe default
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

}