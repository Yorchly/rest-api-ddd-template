namespace Template.Application.DTOs;

public class Result
{
    public bool IsSuccess 
    { 
        get => string.IsNullOrWhiteSpace(ErrorMessage); 
    }
    public string? ErrorMessage { get; protected set; }
    public StatusCode StatusCode { get; protected set; }

    public static Result Success(
        StatusCode statusCode = StatusCode.SUCCESS) => new() { StatusCode = statusCode };
    public static Result Failure(
        string errorMessage, StatusCode statusCode = StatusCode.ERROR) => 
        new() { ErrorMessage = errorMessage, StatusCode = statusCode };
}

public class Result<T> : Result where T : class
{
    public new bool IsSuccess
    {
        get => 
            string.IsNullOrWhiteSpace(ErrorMessage) && 
            Item is not null;
    }
    public T? Item { get; private set; } = default;

    public static Result<T> Success(
        T item, StatusCode statusCode = StatusCode.SUCCESS) => 
        new() 
        { 
            Item = item, StatusCode = statusCode 
        };
    public static Result<T> Failure(
        T? item, 
        string errorMessage, 
        StatusCode statusCode = StatusCode.ERROR) => 
        new() 
        { 
            Item = item, 
            ErrorMessage = errorMessage,
            StatusCode = statusCode
        };
}
