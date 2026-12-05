namespace Flowly.Features.Auth.Services;

public class AuthService(HttpClient http) : IAuthService
{
    public async Task CreateUser()
    {
        var result = await http.PostAsync("/api/auth/register", new StringContent("Teste"));
        Console.WriteLine(await result.Content.ReadAsStringAsync());
    }
}
