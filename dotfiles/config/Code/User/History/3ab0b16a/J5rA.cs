namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

public interface IAuthForm
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}