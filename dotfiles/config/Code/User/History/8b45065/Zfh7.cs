using Microsoft.AspNetCore.Identity;
using Subscrify.Application.Common.Auth.Constants;
using Subscrify.Application.Common.Auth.Mapper;
using Subscrify.Application.Common.Auth.Methods;
using Subscrify.Infrastructure.Identity.Entities;
using Subscrify.Infrastructure.Identity.Extensions;

namespace Subscrify.Infrastructure.Repository;

public interface IAuthRepository
{
    Task<ServiceResult> CreateUser(
        string firstName,
        string lastName,
        string email,
        string password
    );

    Task<ServiceResult> LoginUser(
        string email,
        string password,
        bool isPersist
    );

    Task<ApplicationUser> FindUser(string email);
}

public class AuthRepository(
    UserManager<ApplicationUser> _user,
    SignInManager<ApplicationUser> _sign,
    RoleManager<ApplicationRole> _role
) : IAuthRepository
{
    public async Task<ServiceResult> CreateUser(string firstName, string lastName, string email, string password)
    {
        ApplicationUser user = new()
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = email,
            Email = email,
            Picture = "",
            EmailConfirmed = false
        };

        IdentityResult result = await _user.CreateAsync(user, password);
        if (!result.Succeeded)
            return ServiceResult.ValidationFailure(result.Errors);

        return ServiceResult.Success(AuthMessage.AccountCreatedSuccessfully);
    }

    public Task<ApplicationUser> FindUser(string email)
    {
        throw new NotImplementedException();
    }

    public async Task<ServiceResult> LoginUser(string email, string password, bool isPersist = false)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return ServiceResult.Failure(AuthMessage.InvalidCredentials);

        var signUser = await _sign.PasswordSignInAsync(user, password, isPersist, true);
        Func<Task<ServiceResult>> resultFactory = async () =>
        {
            if (signUser.IsLockedOut)
                return ServiceResult.Failure(AuthMessage.UserLockout);
            if (signUser.IsNotAllowed)
                return ServiceResult.Failure(AuthMessage.EmailNotConfirmed);
            if (signUser.Succeeded)
            {
                await UserRoleExtension.EnsureRoleAsync(_user, user, ApplicationRole.User);
                return ServiceResult.Success(AuthMessage.LoginSuccess);
            }

            return ServiceResult.Failure(AuthMessage.InvalidCredentials);
        };
        return await resultFactory();
    }
}