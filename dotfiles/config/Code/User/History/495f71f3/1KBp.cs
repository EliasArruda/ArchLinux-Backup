using Microsoft.AspNetCore.Identity;

namespace Subscrify.Infrastructure.Identity.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public const string User = "User";
    public const string Friend = "Friend";

    public ApplicationRole()
    {
        Id = Guid.NewGuid();
    }
}