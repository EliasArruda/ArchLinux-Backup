namespace Subscrify.Application.Interfaces;

public interface IAuthUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
}