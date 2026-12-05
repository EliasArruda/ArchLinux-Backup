namespace Subscrify.Domain.Models;

public class AuthUser
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
}