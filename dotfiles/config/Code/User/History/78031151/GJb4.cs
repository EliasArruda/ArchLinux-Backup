using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Web.Infraestructure.Database;

public class AuryDbContext(DbContextOptions<AuryDbContext> options) : DbContext(options)
{

}
