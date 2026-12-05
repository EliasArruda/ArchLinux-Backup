using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TesteAprende.Model;

namespace TesteAprende.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{

}