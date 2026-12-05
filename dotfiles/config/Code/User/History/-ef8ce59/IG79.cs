using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Subscrify.Infrastructure.Identity.Entities;

namespace Subscrify.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{

}