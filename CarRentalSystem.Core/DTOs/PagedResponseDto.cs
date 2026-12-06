public class PagedResponseDto<T>
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public IEnumerable<T> Data { get; set; }
        = Enumerable.Empty<T>();
}