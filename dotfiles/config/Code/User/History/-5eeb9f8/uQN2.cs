using Microsoft.AspNetCore.Identity;
using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Infrastructure.Identity.Extensions;

public class UserRoleExtension(
    UserManager<ApplicationUser> _user
)
{
    public static Func<ServiceCollection> EnsureRoleAsync = async _user =>
    {
        if (await _use)
    };
}