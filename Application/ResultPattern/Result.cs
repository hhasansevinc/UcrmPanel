using System.Net;

namespace Application.ResultPattern;

public class DataResult<T>
{
    public bool Success { get; set; }
    public int DataCount { get; set; }
    public string Message { get; set; } = string.Empty;
    public HttpStatusCode StatusCode { get; set; }
    public T? Data { get; set; }

    public static DataResult<T> Succeed(T data,  string message = "İşlem başarılı", int DataCount = 1, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new DataResult<T>
        {
            Success = true,
            Message = message,
            StatusCode = statusCode,
            Data = data,
            DataCount = DataCount
        };
    }
    public static DataResult<T> Failure(T data,  string message = "İşlem başarısız", int DataCount = 1, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new DataResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Data = data,
            DataCount = DataCount
        };
    }
    public static DataResult<T> Failure(string message = "İşlem başarısız", HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new DataResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            DataCount = 0
        };
    }
}
public class Result
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public HttpStatusCode StatusCode { get; set; }

    public static Result Succeed(string message = "İşlem başarılı", HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new Result { Success = true, Message = message, StatusCode = statusCode };
    }

    public static Result Failure(string message = "İşlem başarısız", HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        return new Result { Success = false, Message = message, StatusCode = statusCode };
    }
}
