
namespace Entities.Abstract;

public class ResultDto<T> where T : class
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }
}

public class ResultDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
