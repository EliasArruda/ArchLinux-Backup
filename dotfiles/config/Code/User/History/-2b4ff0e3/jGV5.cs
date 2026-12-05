namespace FocusFlow.Web.Features.Auth.Models;

public class UserModel
{
    public Guid ID { get; set; } = new Guid();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

}
