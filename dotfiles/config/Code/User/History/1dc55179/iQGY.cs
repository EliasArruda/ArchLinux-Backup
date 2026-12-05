namespace Subscrify.Application.Common.Auth.Methods;

public class ServiceResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;

    public static ServiceResult Success() => new ServiceResult { }
}