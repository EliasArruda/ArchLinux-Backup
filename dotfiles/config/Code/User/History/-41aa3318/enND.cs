using Microsoft.AspNetCore.Identity;

namespace BlazorAprende.Services;

public interface IAuthService
{
    Task<IdentityResult> CreateUser(string email, string password);
    Task<IdentityUser> FindUser(string email);
    Task<IdentityResult> CreateRole(string roleName);
    Task<IdentityResult> AddRole(string email, string roleName);
    Task Logout();
    Task<bool> LoginUser(string email, string password);
}
public class AuthServices(
    UserManager<IdentityUser> _user,
    SignInManager<IdentityUser> _sign,
    RoleManager<IdentityRole> _role
) : IAuthService
{
    public async Task<IdentityResult> AddRole(string email, string roleName)
    {
        await CreateRole(roleName);
        var user = await FindUser(email);
        var result = await _user.AddToRoleAsync(user, roleName);
        if (!result.Succeeded)
            throw new Exception("Problemas em criar role");
        return result;
    }

    public async Task<IdentityResult> CreateRole(string roleName)
    {
        if (await _role.RoleExistsAsync(roleName))
            throw new Exception("Role ja existente");
        var result = await _role.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
            throw new Exception("Problemas ao criar role");
        return result;
    }

    public async Task<IdentityResult> CreateUser(string email, string password)
    {
        if (await _user.FindByEmailAsync(email) is not null)
            throw new InvalidOperationException("Usuario existente");

        var user = new IdentityUser { UserName = email, Email = email };
        var result = await _user.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var erros = result.Errors.Select(e => e.Description);
            throw new Exception(string.Join("|", erros));
        }
        return result;
    }

    public async Task<IdentityUser> FindUser(string email)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            throw new Exception("Usuario não existe");
        return user;
    }

    public async Task<bool> LoginUser(string email, string password)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is not null && await _user.CheckPasswordAsync(user, password))
        {
            var result = await _sign.PasswordSignInAsync(user, password, true, false);
            if (result.Succeeded)
            {
                await AddRole(user.Email!, "usuario");
                return true;
            }
        }
        return false;
    }

    public async Task Logout()
    {
        await _sign.SignOutAsync();
    }
}