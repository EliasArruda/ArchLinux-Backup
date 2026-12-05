namespace Flowly.Features.Auth.Services;

public class AuthService(HttpClient http) : IAuthService
{
    public async Task CreateUser()
    {
        return await http.PostAsync("", "");
    }
}
