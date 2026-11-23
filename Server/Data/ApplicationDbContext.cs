using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Server.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Server.Data.AnoLetivo> AnoLetivo { get; set; } = default!;
        public DbSet<Server.Data.Empresa> Empresa { get; set; } = default!;
    }
}
