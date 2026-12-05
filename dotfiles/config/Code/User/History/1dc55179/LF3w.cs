namespace Subscrify.Application.Common.Auth.Methods;

public class ServiceResult<T> where T : string, IEnumerable<string>
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }

    public static ServiceResult Success(string? message = "Success")
        => new ServiceResult { Succeeded = true, Message = message };
    public static ServiceResult Failure(string message = "Error")
        => new ServiceResult { Succeeded = false, Message = message };
}