using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public record CreateRequestDto
{
    [Required(ErrorMessage = "FirstName required."), MinLength(3)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "LastName required"), MinLength(3)]
    public string LastName
    {
        get; set;
    } = string.Empty;

    [Required(ErrorMessage = "Email required"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [PasswordAnnotation]
    public string Password { get; set; } = string.Empty;
}
