using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Flowly.Infrastructure;

public class AppDbContext() : IdentityDbContext<IdentityUser>
{

}
