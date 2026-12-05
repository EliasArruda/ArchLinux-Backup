using Microsoft.AspNetCore.Identity;

namespace Subscrify.Application.Common.Auth.Mapper;

public class AuthMapper
{
    public static string MapError(IEnumerable<IdentityError> error)
        => error.Select(e => e.Description);
}