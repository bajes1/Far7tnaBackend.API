namespace Far7tnaBackend.Application.Common;
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new() { Success = true, Data = data, Message = message };
    public static ApiResponse<T> Fail(string message) => new() { Success = false, Message = message };
}

public class PagedResponse<T> : ApiResponse<IEnumerable<T>>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }

    public static PagedResponse<T> Of(IEnumerable<T> items, int page, int pageSize, int total, string? message = null)
        => new() { Success = true, Data = items, Message = message, Page = page, PageSize = pageSize, Total = total };
}
