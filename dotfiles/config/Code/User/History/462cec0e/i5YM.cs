using Subscrify.Web.Components.UI.Primitives.Template.FormTemplate;

namespace Subscrify.Application.DTOs.Auth;

public record AuthUserRegisterDto : IUserForm
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
