using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public record CreateRequestDto
{
    [Required(ErrorMessage = "Full-Name required")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string LastName
    {
        get; set;
    } = string.Empty;

    [Required(ErrorMessage = "Email required"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [PasswordAnnotation]
    public string Password { get; set; } = string.Empty;
}
