using Microsoft.AspNetCore.Identity;
using Subscrify.Application.Common.Auth.Mapper;

namespace Subscrify.Application.Common.Auth.Methods;


public class ServiceResult
{
    public bool Succeeded { get; protected set; }
    public string? Message { get; protected set; }
    public IEnumerable<string>? Errors { get; protected set; }

    public static ServiceResult Success(string? message = "Success")
        => new ServiceResult { Succeeded = true, Message = message };
    public static ServiceResult Failure(string message = "Error")
        => new ServiceResult { Succeeded = false, Message = message };

    public static ServiceResult ValidationFailure(IEnumerable<IdentityError> error)
        => new()
        {
            Succeeded = false,
            Errors = AuthMapper.MapError(error)
        };
}