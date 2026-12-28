using Microsoft.EntityFrameworkCore;

namespace pos_api.Models
{
    public abstract class PosDbContext : DbContext
    {
        protected PosDbContext(DbContextOptions options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder) { }
    }
}
