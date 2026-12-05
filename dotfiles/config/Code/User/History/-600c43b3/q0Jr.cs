using Microsoft.AspNetCore.Identity;
using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Application.Common.Auth.Methods;

public class UserRoleExtension(
    UserManager<ApplicationUser> _user
)
{

}