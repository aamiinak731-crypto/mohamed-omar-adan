using Microsoft.EntityFrameworkCore;
using ASPCRUDAssignment.Models;

namespace ASPCRUDAssignment.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(eb =>
            {
                // Ensure SQL Server column is decimal(18,2) to avoid truncation warnings
                eb.Property(o => o.Price).HasPrecision(18, 2);
            });
        }
    }
}