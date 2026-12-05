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

    [Required(ErrorMessage = AuthMessage.FieldRequired)]
    [EmailAddress(ErrorMessage = "The field must be a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = AuthMessage.FieldRequired)]
    [RegularExpression(".*[A-Z].*", ErrorMessage = "Must contain an uppercase letter")]
    [RegularExpression(".*\\d.*", ErrorMessage = "Must contain a number")]
    [RegularExpression(".*[^a-zA-Z0-9\\s].*", ErrorMessage = "Must contain a special character")]
    public string Password { get; set; } = string.Empty;
}
