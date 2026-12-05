namespace Subscrify.Application.Common.Auth.Methods;

public class ServiceResult<T> where T : IEnumerable<string>
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }

    public static ServiceResult<T> Success(string? message = "Success")
        => new ServiceResult<T> { Succeeded = true, Message = message };
    public static ServiceResult<T> Failure(string message = "Error")
        => new ServiceResult<T> { Succeeded = false, Message = message };
}

public class ServiceResult
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }

    public static ServiceResult Success(string? message = "Success")
        => new ServiceResult { Succeeded = true, Message = message };
    public static ServiceResult Failure(string message = "Error")
        => new ServiceResult { Succeeded = false, Message = message };
}