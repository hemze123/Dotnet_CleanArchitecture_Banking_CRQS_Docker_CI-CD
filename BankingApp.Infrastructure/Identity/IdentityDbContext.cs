using Microsoft.EntityFrameworkCore;

namespace BankingApp.Infrastructure.Identity
{
    // Minimal DbContext placeholder, not wired to application
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }
        public DbSet<ApplicationUser> Users { get; set; }
    }
}
