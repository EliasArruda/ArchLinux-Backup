using Microsoft.AspNetCore.Components;
using Subscrify.Application.DTOs.Auth;
using Subscrify.Application.Services;

namespace Subscrify.Web.Components.Pages.Auth.Login;

public partial class Login : ComponentBase
{
    [Inject]
    public IAuthService _service { get; set; } = default!;

    [Inject]
    public NavigationManager _nav { get; set; } = default!;

    public string _message { get; set; } = null!;
    public async Task OnValidSubmit(AuthUserDto dto)
    {
        var user = await _service.LoginUser(
            dto.Email,
            dto.Password,
            false
        );
        if (!user.Succeeded)
        {
            Console.WriteLine(_message);
            _message = string.Join(Environment.NewLine, user.Errors!);
        }
        else
            _nav.NavigateTo("auth/login");
    }
}
