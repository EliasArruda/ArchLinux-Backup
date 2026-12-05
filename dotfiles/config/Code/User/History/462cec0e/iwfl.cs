using System.ComponentModel.DataAnnotations;
using Subscrify.Application.Common.Auth.Constants;
using Subscrify.Web.Components.UI.Primitives.Template.FormTemplate;
using Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

namespace Subscrify.Application.DTOs.Auth;

public class AuthUserRegisterDto : IAuthForm
{
    [Required(ErrorMessage = AuthMessage.FieldRequired)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = AuthMessage.FieldRequired)]
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
