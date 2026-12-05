namespace Subscrify.Application.Common.Auth.Methods;

public class ServiceResult
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }

    public static ServiceResult Success(string? message = null) => new ServiceResult { Succeeded = true, Message = message };
}