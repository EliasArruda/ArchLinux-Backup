using Subscrify.Infrastructure.Repository;

namespace Subscrify.Application.Services;

public class AuthService(
    IAuthRepository _repository
) : IAuthRepository
{

}