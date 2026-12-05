using Microsoft.AspNetCore.Identity;

namespace Subscrify.Infrastructure.Identity.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public const string User {get;set;} = "";
}