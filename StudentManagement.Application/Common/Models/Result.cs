namespace StudentManagement.Application.Common.Models;

public class Result
{
    public bool Succeeded { get; init; }
    public string Error { get; init; } = string.Empty;

    public static Result Success() => new() { Succeeded = true };

    public static Result Failure(string error) => new()
    {
        Succeeded = false,
        Error = error
    };
}

public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data) => new()
    {
        Succeeded = true,
        Data = data
    };

    public static new Result<T> Failure(string error) => new()
    {
        Succeeded = false,
        Error = error
    };
}