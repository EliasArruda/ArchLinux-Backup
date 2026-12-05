using Microsoft.AspNetCore.Identity;
using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Application.Common.Auth.Methods;

public class EnsureUserRoleAsync(UserManager<ApplicationUser> _user, string roleName)
{

}