using System.ComponentModel.DataAnnotations;
using Subscrify.Application.Common.Auth.Constants;

namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

public interface IAuthForm
{
    [Required(ErrorMessage = FormMessage.RequiredMessage("Teste"))]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string FirstName { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = FormMessage.NameError)]
    public string LastName { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = FormMessage.EmailError)]
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}