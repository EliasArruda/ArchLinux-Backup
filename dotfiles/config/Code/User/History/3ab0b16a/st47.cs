using System.ComponentModel.DataAnnotations;
using Subscrify.Application.Common.Auth.Constants;

namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

public interface IAuthForm
{
    [Required]
    [StringLength(100, FormMessage.NameError)]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}