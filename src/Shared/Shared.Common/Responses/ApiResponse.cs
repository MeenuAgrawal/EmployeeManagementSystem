namespace Shared.Commom.Responses;

public class ApiResponse<T>
{
 public bool Success { get; set; }
 public string Message { get; set; } = string.Empty;
 public T? Data { get; set; }
 public List<string>? Errors { get; set; }
 public int StatusCode { get; set; }
 public Guid CorrelationId { get; set; }
 public string? Token { get; set; }

 public static ApiResponse<T> SuccessResponse(T data, string message ="Request completed successfully")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }
    public static ApiResponse<T> FailureResponse(string message , List<string>? errors = null, int statusCode = 500)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors, 
            StatusCode = statusCode,
        };
    }
}
