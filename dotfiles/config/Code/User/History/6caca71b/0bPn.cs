using Microsoft.AspNetCore.Components;
using Subscrify.Application.DTOs.Auth;
using Subscrify.Application.Services;

namespace Subscrify.Web.Components.Pages.Auth.Register;

public partial class Register : ComponentBase
{
    [Inject]
    public IAuthService _service { get; set; } = default!;

    [Inject]
    public NavigationManager _nav { get; set; } = default!;

    public string _message { get; set; } = string.Empty;
    public async Task OnValidSubmit(AuthUserDto dto)
    {
        var user = await _service.CreateUser(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Password
        );
        if (!user.Succeeded)
            _message = string.Join(Environment.NewLine, user.Errors!.Where(e => e.Contains("Email")));
        else
            _nav.NavigateTo("auth/login");
    }
}
