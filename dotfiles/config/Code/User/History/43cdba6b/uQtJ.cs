using Microsoft.AspNetCore.Identity;

namespace Flowly.Infrastructure.Custom;

public sealed class CustomIdentityError : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return base.DuplicateEmail(email);
    }
}
