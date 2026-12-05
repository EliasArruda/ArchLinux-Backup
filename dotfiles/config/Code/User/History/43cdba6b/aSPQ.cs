using Microsoft.AspNetCore.Identity;

namespace Flowly.Infrastructure.Custom;

public sealed class CustomIdentityError : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return new()
        {
            Code = nameof(DuplicateEmail),
            Description = $"{email} already exists, please log in."
        };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new()
        {
            Code = nameof(DuplicateUserName),
            Description = $"{userName} already exists, please log in."
        };
    }
}
