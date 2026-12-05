using Subscrify.Application.Common.Auth.Mapper;

namespace Subscrify.Application.Common.Auth.Methods;

public class ServiceResult<T> where T : IEnumerable<string>
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }

    public static ServiceResult<T> Failure(T message)
        => new ServiceResult<T> { Succeeded = false, Message = AuthMapper<T>.MapError(message) };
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