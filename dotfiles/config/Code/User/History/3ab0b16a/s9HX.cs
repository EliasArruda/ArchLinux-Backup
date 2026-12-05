using System.ComponentModel.DataAnnotations;

namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

public interface IAuthForm
{
    [Required]
    [StringLength(100, )]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}