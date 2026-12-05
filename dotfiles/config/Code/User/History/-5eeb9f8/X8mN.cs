using Microsoft.AspNetCore.Identity;
using Npgsql.Replication;
using Subscrify.Application.Common.Auth.Constants;
using Subscrify.Application.Common.Auth.Methods;
using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Infrastructure.Identity.Extensions;

public static class UserRoleExtension
{
    public static async Task EnsureRoleAsync(
        this UserManager<ApplicationUser> _user,
        ApplicationUser user,
        string roleName
    )
    {
        if (await _user.IsInRoleAsync(user, roleName))
            await _user.AddToRoleAsync(user, roleName);
    }

    public static async Task EnsureRoleAndSuccessAsync(
        this UserManager<ApplicationUser> _user,
        ApplicationUser user,
        ServiceResult _service,
        string roleName
    )
    {
        await UserRoleExtension.EnsureRoleAsync(_user, user, ApplicationRole.User);
        return ServiceResult.Success(AuthMessage.LoginSuccess);
    }
}