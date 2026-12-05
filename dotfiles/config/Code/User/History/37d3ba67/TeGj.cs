using Microsoft.AspNetCore.Identity;

namespace Flowly.Infrastructure.Models.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
}
