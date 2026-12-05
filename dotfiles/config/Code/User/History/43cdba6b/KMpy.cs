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
}
