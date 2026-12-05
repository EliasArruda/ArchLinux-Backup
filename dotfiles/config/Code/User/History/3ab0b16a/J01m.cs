using System.ComponentModel.DataAnnotations;
using Subscrify.Application.Common.Auth.Constants;

namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

public interface IAuthForm
{
    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string? LastName { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [EmailAddress(ErrorMessage = FormMessage.EmailError)]
    public string Email { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [Range(8, 32)]
    public string Password { get; set; }
}
public interface IAuthForm
{
    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string? LastName { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [EmailAddress(ErrorMessage = FormMessage.EmailError)]
    public string Email { get; set; }

    [Required(ErrorMessage = FormMessage.RequiredMessage)]
    [Range(8, 32)]
    public string Password { get; set; }
}