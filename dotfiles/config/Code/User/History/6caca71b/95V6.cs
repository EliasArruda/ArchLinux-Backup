using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Subscrify.Application.Common.Auth.Mapper;
using Subscrify.Application.Common.Auth.Methods;
using Subscrify.Application.DTOs.Auth;
using Subscrify.Application.Services;

namespace Subscrify.Web.Components.Pages.Auth.Register;

public partial class Register : ComponentBase
{
    [Inject]
    public IAuthService _service { get; set; } = default!;

    [Inject]
    public NavigationManager _nav { get; set; } = default!;

    public string? _message { get; set; } = string.Empty;
    public async Task OnValidSubmit(AuthUserRegisterDto dto)
    {
        var user = await _service.CreateUser(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Password
        );
        if (!user.Succeeded)
            _message = user.Errors!.FirstOrDefault();
        Console.WriteLine();
    }
    public async Task OnInvalidSubmit()
    {
    }
}
