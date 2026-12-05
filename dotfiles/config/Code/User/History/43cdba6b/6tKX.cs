using Microsoft.AspNetCore.Identity;

namespace Flowly.Infrastructure.Custom;

public sealed class CustomIdentityError : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return new()
        {
            Code = nameof(DuplicateEmail),
            Description = ""
        };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new()
        {
            Code = nameof(DuplicateUserName),
            Description = "Email already exists"
        };
    }
}
