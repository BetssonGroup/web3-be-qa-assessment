namespace Collatz.Api.Public;

public class CollatzResponse
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorDetails { get; set; }
}

public class CollatzResponse<T> : CollatzResponse
{
    public CollatzResponse() { }
    public CollatzResponse(T data)
    {
        Data = data;
        IsSuccess = true;
    }
    public T? Data { get; }
}
