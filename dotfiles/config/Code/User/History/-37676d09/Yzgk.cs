using Microsoft.AspNetCore.Identity;

namespace Subscrify.Application.Common.Auth.Mapper;

public class AuthMapper<T>
{
    public static IEnumerable<string> MapError(IEnumerable<IdentityError> error)
        => error.Select(e => e.Description);
}