using Microsoft.EntityFrameworkCore;
using BackendSupportPortal.Models; // ✅ Correct namespace for the models

namespace BackendSupportPortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Call> Calls { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Seed data
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Alice", PhoneNumber = "1234567890" },
                new Customer { Id = 2, Name = "Bob", PhoneNumber = "9876543210" }
            );

            modelBuilder.Entity<Call>().HasData(
                new Call { Id = 1, PhoneNumber = "1234567890", Description = "Support needed for product X" },
                new Call { Id = 2, PhoneNumber = "9876543210", Description = "Issue with billing" }
            );
        }
    }
}  
//http://localhost:5097/api/call/by-number/9876543210