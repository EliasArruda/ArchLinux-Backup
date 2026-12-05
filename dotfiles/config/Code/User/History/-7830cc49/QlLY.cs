using Microsoft.AspNetCore.Identity;
using Subscrify.Application.Interfaces;

namespace Subscrify.Infrastructure.Identity.Auth;

public class ApplicationUser : IdentityUser<Guid>, IAuthUser

{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ApplicationUser()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
