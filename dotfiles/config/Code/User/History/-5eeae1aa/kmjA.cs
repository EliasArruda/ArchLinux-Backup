using System.ComponentModel.DataAnnotations;
using Flowly.Features.Auth.CustomAnnotation;

namespace Flowly.Features.Auth.DTOs;

public sealed record LoginRequestDto
{
    [Required(ErrorMessage = "Email required"), EmailAddress]
    public string Email
    {
        get; set;
    } = string.Empty;

    [Required(ErrorMessage = "Password required")]
    public string Password
    {
        get; set;
    } = string.Empty;
};
