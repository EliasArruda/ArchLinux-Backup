using Microsoft.AspNetCore.Identity;

namespace Subscrify.Application.Common.Auth.Mapper;

public class AuthMapper
{
    public static IEnumerable<string> MapError(IEnumerable<IdentityError> error)
        => error.Select(e => e.Description);
    public static string MapErrorConvertInString(IEnumerable<string> error)
        => error.Select(e => e).ToString()!;
}