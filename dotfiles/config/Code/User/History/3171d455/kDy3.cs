using Subscrify.Application.Common.Auth.Methods;
using Subscrify.Infrastructure.Identity.Entities;
using Subscrify.Infrastructure.Repository;

namespace Subscrify.Application.Services;

public interface IAuthService
{
    Task<ServiceResult> CreateUser(string firstName, string lastName, string email, string password);
    Task<ServiceResult> LoginUser(string email, string password, bool isPersist);
}

public class AuthService(
    IAuthRepository _repository
) : IAuthService
{
    public async Task<ServiceResult> CreateUser(string firstName, string lastName, string email, string password)
        => await _repository.CreateUser(
            firstName,
            lastName,
            email,
            password
        );

    public Task<ApplicationUser> FindUser(string email)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> LoginUser(string email, string password, bool isPersist)
        => _repository.LoginUser(email, password, isPersist);
}