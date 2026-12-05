using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Subscrify.Application.Common.Auth.Mapper;
using Subscrify.Application.Common.Auth.Methods;
using Subscrify.Application.DTOs.Auth;
using Subscrify.Application.Services;

namespace Subscrify.Web.Components.Pages.Auth.Register;

public partial class Register(
    IAuthService _service,
    NavigationManager _nav
) : ComponentBase
{
    public string? _message { get; set; }
    public async Task OnValidSubmit(AuthUserRegisterDto dto)
    {
        var user = await _service.CreateUser(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Password
        );
        if (!user.Succeeded)
            _message = AuthMapper.MapErrorConvertInString(user.Errors!);
        Console.WriteLine(_message);
    }
    public async Task OnInvalidSubmit()
    {
        Console.WriteLine("Erro gerado");
    }
}
