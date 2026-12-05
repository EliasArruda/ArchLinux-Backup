using Microsoft.AspNetCore.Identity;

namespace Subscrify.Application.Common.Auth.Mapper;

public class AuthMapper<T> where T : IEnumerable<IdentityError>
{
    public static IEnumerable<string> MapError(T error)
        => error.Select(e => e.Description);
}